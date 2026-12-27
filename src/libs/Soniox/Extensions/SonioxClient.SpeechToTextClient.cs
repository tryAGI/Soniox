#nullable enable
#pragma warning disable MEAI001 // MEAI speech-to-text abstractions are preview-gated; opt in.

using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Soniox;

/// <summary>
/// Speech-to-text on <see cref="SonioxClient"/>: a native typed surface
/// (<see cref="TranscribeAsync"/>, <see cref="TranscribeStreamingAsync"/>) with
/// no MEAI types, plus the MEAI <see cref="ISpeechToTextClient"/> adapter
/// delegating to it.
/// <para>
/// Non-streaming uploads the audio to <c>/v1/files</c>, creates an async
/// transcription job via <c>/v1/transcriptions</c>, polls until
/// <c>completed</c>, and returns the fetched transcript.
/// </para>
/// <para>
/// Streaming opens a WebSocket connection to
/// <c>wss://stt-rt.soniox.com/transcribe-websocket</c>, sends the initial
/// configuration message, streams the audio as binary frames, and yields
/// non-final (interim) and final token groups as updates.
/// </para>
/// </summary>
public partial class SonioxClient : ISpeechToTextClient
{
    /// <summary>
    /// WebSocket endpoint for Soniox real-time transcription.
    /// </summary>
    public const string RealtimeWebSocketUrl = "wss://stt-rt.soniox.com/transcribe-websocket";

    private SpeechToTextClientMetadata? _speechMetadata;

    /// <inheritdoc />
    object? ISpeechToTextClient.GetService(Type serviceType, object? serviceKey) =>
        serviceType is null ? throw new ArgumentNullException(nameof(serviceType)) :
        serviceKey is not null ? null :
        serviceType == typeof(SpeechToTextClientMetadata) ? (_speechMetadata ??= new("soniox", new Uri(DefaultBaseUrl))) :
        serviceType.IsInstanceOfType(this) ? this :
        null;

    /// <summary>
    /// Native async batch transcription: upload, create job, poll, fetch transcript.
    /// </summary>
    public async Task<SonioxTranscriptionResult> TranscribeAsync(
        Stream audioSpeechStream,
        SonioxTranscriptionOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audioSpeechStream);

        // Buffer the audio stream to a byte[] — Soniox's file upload API is
        // byte-oriented (multipart/form-data).
        byte[] audioBytes;
        if (audioSpeechStream is MemoryStream msAligned
            && msAligned.Position == 0
            && msAligned.TryGetBuffer(out var seg)
            && seg.Array is not null
            && seg.Offset == 0
            && seg.Count == msAligned.Length)
        {
            audioBytes = seg.Array;
        }
        else
        {
            using var copyStream = new MemoryStream();
            await audioSpeechStream.CopyToAsync(copyStream, 81920, cancellationToken).ConfigureAwait(false);
            audioBytes = copyStream.ToArray();
        }

        string filename = options?.Filename ?? $"audio-{Guid.NewGuid():N}.bin";

        var uploaded = await Files.UploadFileAsync(
            file: audioBytes,
            filename: filename,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        string model = options?.ModelId is { Length: > 0 } m ? m : DefaultAsyncModel;
        IList<string>? languageHints = options?.LanguageHints is { Count: > 0 } hints
            ? hints.ToList()
            : options?.Language is { Length: > 0 } lang
                ? new List<string> { lang }
                : null;

        var transcription = await Transcriptions.CreateTranscriptionAsync(
            model: model,
            fileId: uploaded.Id,
            languageHints: languageHints,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        // Poll until the job reaches a terminal state.
        string id = transcription.Id.ToString();
        while (transcription.Status is TranscriptionStatus.Queued or TranscriptionStatus.Processing)
        {
            await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
            transcription = await Transcriptions.GetTranscriptionAsync(
                transcriptionId: transcription.Id,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        if (transcription.Status is TranscriptionStatus.Error)
        {
            throw new InvalidOperationException(
                $"Soniox transcription {id} failed: {transcription.ErrorType} — {transcription.ErrorMessage}");
        }

        var transcript = await Transcriptions.GetTranscriptionTranscriptAsync(
            transcriptionId: transcription.Id,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        TimeSpan? endTime = transcription.AudioDurationMs is int ms && ms > 0
            ? TimeSpan.FromMilliseconds(ms)
            : null;

        SonioxRealtimeToken[] tokens = transcript.Tokens
            .Select(static token => new SonioxRealtimeToken(
                Text: token.Text,
                StartMs: token.StartMs,
                EndMs: token.EndMs,
                Confidence: token.Confidence,
                Speaker: token.Speaker,
                Language: token.Language,
                IsAudioEvent: token.IsAudioEvent,
                TranslationStatus: token.TranslationStatus,
                IsFinal: true))
            .ToArray();

        return new SonioxTranscriptionResult
        {
            Text = transcript.Text,
            RawRepresentation = transcript,
            ResponseId = id,
            ModelId = transcription.Model,
            StartTime = TimeSpan.Zero,
            EndTime = endTime,
            Tokens = tokens,
            Speakers = DistinctSpeakers(tokens),
            Languages = DistinctLanguages(tokens),
        };
    }

    /// <summary>
    /// Native real-time streaming transcription over WebSocket. Yields
    /// <see cref="SonioxTranscriptionUpdateKind.SessionOpen"/>, then interim/final
    /// text updates (or an <see cref="SonioxTranscriptionUpdateKind.Error"/>
    /// update when the server reports an error), then
    /// <see cref="SonioxTranscriptionUpdateKind.SessionClose"/>.
    /// </summary>
    public async IAsyncEnumerable<SonioxTranscriptionUpdate> TranscribeStreamingAsync(
        Stream audioSpeechStream,
        SonioxStreamingTranscriptionOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audioSpeechStream);

        // Pull the API key from the Authorizations list populated by the
        // Bearer constructor, then authenticate the WebSocket upgrade request.
        string? apiKey = null;
        for (int i = 0; i < Authorizations.Count; i++)
        {
            var auth = Authorizations[i];
            if (auth is { Type: "Http", Value: { Length: > 0 } value })
            {
                apiKey = value;
                break;
            }
        }

        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException(
                "No API key found in SonioxClient.Authorizations. Construct the client with a (permanent or temporary) API key.");
        }

        string model = options?.ModelId is { Length: > 0 } m ? m : DefaultRealtimeModel;
        string responseId = Guid.NewGuid().ToString("N");

        var realtime = new Realtime.SonioxRealtimeClient(apiKey);
        await using (realtime.ConfigureAwait(false))
        {
            await realtime.ConnectAsync(cancellationToken: cancellationToken).ConfigureAwait(false);

            await realtime.SendRealtimeConfigAsync(
                CreateRealtimeConfig(options, model),
                cancellationToken).ConfigureAwait(false);

            yield return new SonioxTranscriptionUpdate
            {
                Kind = SonioxTranscriptionUpdateKind.SessionOpen,
                ResponseId = responseId,
                ModelId = model,
            };

            // Stream audio in a background task. End-of-stream is signaled with
            // an empty binary frame.
            var sendTask = Task.Run(async () =>
            {
                try
                {
                    var buffer = new byte[8192];
                    int bytesRead;
                    while ((bytesRead = await audioSpeechStream.ReadAsync(
                        buffer.AsMemory(0, buffer.Length),
                        cancellationToken).ConfigureAwait(false)) > 0)
                    {
                        await realtime.SendAsync(
                            new ArraySegment<byte>(buffer, 0, bytesRead),
                            WebSocketMessageType.Binary,
                            endOfMessage: true,
                            cancellationToken).ConfigureAwait(false);
                    }

                    await realtime.SendAsync(
                        ArraySegment<byte>.Empty,
                        WebSocketMessageType.Binary,
                        endOfMessage: true,
                        cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }
            }, cancellationToken);

            await foreach (var @event in realtime.ReceiveUpdatesAsync(cancellationToken).ConfigureAwait(false))
            {
                if (@event.IsRealtimeError && @event.RealtimeError is { } error)
                {
                    yield return new SonioxTranscriptionUpdate
                    {
                        Kind = SonioxTranscriptionUpdateKind.Error,
                        ResponseId = responseId,
                        ModelId = model,
                        ErrorCode = error.ErrorCode,
                        ErrorMessage = error.ErrorMessage,
                        RawRepresentation = error,
                    };
                    break;
                }

                if (@event.IsRealtimeResult && @event.RealtimeResult is { } result)
                {
                    var update = ParseRealtimeResultFrame(result, responseId, model, out bool isFinished);
                    if (update is not null)
                    {
                        yield return update;
                    }

                    if (isFinished)
                    {
                        break;
                    }
                }
            }

            yield return new SonioxTranscriptionUpdate
            {
                Kind = SonioxTranscriptionUpdateKind.SessionClose,
                ResponseId = responseId,
                ModelId = model,
            };

            try
            {
                await sendTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
            catch (WebSocketException)
            {
                // The receive loop can finish before the final empty frame is sent.
            }
        }
    }

    /// <summary>
    /// Builds the WebSocket configuration frame from native streaming options.
    /// </summary>
    internal static Realtime.RealtimeConfig CreateRealtimeConfig(
        SonioxStreamingTranscriptionOptions? options,
        string model)
    {
        List<string>? languageHints = options?.LanguageHints?
            .Where(static hint => !string.IsNullOrWhiteSpace(hint))
            .ToList();

        List<string>? configuredLanguageHints = languageHints is { Count: > 0 }
            ? languageHints
            : !string.IsNullOrEmpty(options?.Language)
                ? new List<string> { options.Language }
                : null;

        return new Realtime.RealtimeConfig
        {
            Model = model,
            AudioFormat = options?.AudioFormat ?? "auto",
            SampleRate = options?.SampleRate,
            NumChannels = options?.NumChannels,
            LanguageHints = configuredLanguageHints,
            LanguageHintsStrict = options?.LanguageHintsStrict,
            EnableSpeakerDiarization = options?.EnableSpeakerDiarization,
            EnableLanguageIdentification = options?.EnableLanguageIdentification,
            EnableEndpointDetection = options?.EnableEndpointDetection,
            MaxEndpointDelayMs = options?.MaxEndpointDelayMs,
            EndpointSensitivity = options?.EndpointSensitivity,
            EndpointLatencyAdjustmentLevel = options?.EndpointLatencyAdjustmentLevel,
            ClientReferenceId = options?.ClientReferenceId,
        };
    }

    /// <inheritdoc />
    async Task<SpeechToTextResponse> ISpeechToTextClient.GetTextAsync(
        Stream audioSpeechStream,
        SpeechToTextOptions? options,
        CancellationToken cancellationToken)
    {
        var result = await TranscribeAsync(
            audioSpeechStream,
            ToNativeTranscriptionOptions(options),
            cancellationToken).ConfigureAwait(false);

        return new SpeechToTextResponse(result.Text)
        {
            RawRepresentation = result.RawRepresentation,
            ResponseId = result.ResponseId,
            ModelId = result.ModelId,
            StartTime = result.StartTime,
            EndTime = result.EndTime,
            AdditionalProperties = new AdditionalPropertiesDictionary
            {
                [SonioxSpeechToTextPropertyNames.Tokens] = result.Tokens,
            },
        };
    }

    /// <inheritdoc />
    async IAsyncEnumerable<SpeechToTextResponseUpdate> ISpeechToTextClient.GetStreamingTextAsync(
        Stream audioSpeechStream,
        SpeechToTextOptions? options,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var update in TranscribeStreamingAsync(
            audioSpeechStream,
            ToNativeStreamingTranscriptionOptions(options),
            cancellationToken).ConfigureAwait(false))
        {
            if (update.Kind is SonioxTranscriptionUpdateKind.Error)
            {
                throw new InvalidOperationException(
                    $"Soniox WebSocket error {update.ErrorCode}: {update.ErrorMessage}");
            }

            yield return ToMeaiUpdate(update);
        }
    }

    internal static SonioxTranscriptionOptions ToNativeTranscriptionOptions(SpeechToTextOptions? options)
    {
        string? filename = options?.AdditionalProperties?.TryGetValue("filename", out var fn) == true && fn is string fns
            ? fns
            : null;

        return new SonioxTranscriptionOptions
        {
            ModelId = options?.ModelId,
            Language = options?.SpeechLanguage,
            Filename = filename,
        };
    }

    internal static SonioxStreamingTranscriptionOptions ToNativeStreamingTranscriptionOptions(SpeechToTextOptions? options)
    {
        List<string>? languageHints = null;
        string? audioFormat = null;
        int? sampleRate = null;
        int? numChannels = null;
        bool? languageHintsStrict = null;
        bool? enableSpeakerDiarization = null;
        bool? enableLanguageIdentification = null;
        bool? enableEndpointDetection = null;
        int? maxEndpointDelayMs = null;
        double? endpointSensitivity = null;
        int? endpointLatencyAdjustmentLevel = null;
        string? clientReferenceId = null;

        if (options?.AdditionalProperties is { } props)
        {
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.AudioFormat, out var afObj) && afObj is string afs)
            {
                audioFormat = afs;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.SampleRate, out var srObj) && srObj is int sr)
            {
                sampleRate = sr;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.NumChannels, out var ncObj) && ncObj is int nc)
            {
                numChannels = nc;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.LanguageHints, out var lhObj))
            {
                languageHints = lhObj switch
                {
                    string singleHint when !string.IsNullOrWhiteSpace(singleHint) => new List<string> { singleHint },
                    IEnumerable<string> hints => hints.Where(static hint => !string.IsNullOrWhiteSpace(hint)).ToList(),
                    _ => null,
                };
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.LanguageHintsStrict, out var lhsObj) && lhsObj is bool lhs)
            {
                languageHintsStrict = lhs;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.EnableSpeakerDiarization, out var dObj) && dObj is bool d)
            {
                enableSpeakerDiarization = d;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.EnableLanguageIdentification, out var lidObj) && lidObj is bool lid)
            {
                enableLanguageIdentification = lid;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.EnableEndpointDetection, out var eedObj) && eedObj is bool eed)
            {
                enableEndpointDetection = eed;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.MaxEndpointDelayMs, out var medObj) && medObj is int med)
            {
                maxEndpointDelayMs = med;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.EndpointSensitivity, out var esObj) && esObj is double es)
            {
                endpointSensitivity = es;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.EndpointLatencyAdjustmentLevel, out var elaObj) && elaObj is int ela)
            {
                endpointLatencyAdjustmentLevel = ela;
            }
            if (props.TryGetValue(SonioxSpeechToTextPropertyNames.ClientReferenceId, out var crObj) && crObj is string cr)
            {
                clientReferenceId = cr;
            }
        }

        return new SonioxStreamingTranscriptionOptions
        {
            ModelId = options?.ModelId,
            Language = options?.SpeechLanguage,
            LanguageHints = languageHints,
            AudioFormat = audioFormat,
            SampleRate = sampleRate,
            NumChannels = numChannels,
            LanguageHintsStrict = languageHintsStrict,
            EnableSpeakerDiarization = enableSpeakerDiarization,
            EnableLanguageIdentification = enableLanguageIdentification,
            EnableEndpointDetection = enableEndpointDetection,
            MaxEndpointDelayMs = maxEndpointDelayMs,
            EndpointSensitivity = endpointSensitivity,
            EndpointLatencyAdjustmentLevel = endpointLatencyAdjustmentLevel,
            ClientReferenceId = clientReferenceId,
        };
    }

    private static SpeechToTextResponseUpdate ToMeaiUpdate(SonioxTranscriptionUpdate update)
    {
        var meaiUpdate = update.Text is { } text
            ? new SpeechToTextResponseUpdate(text)
            : new SpeechToTextResponseUpdate();

        meaiUpdate.Kind = update.Kind switch
        {
            SonioxTranscriptionUpdateKind.SessionOpen => SpeechToTextResponseUpdateKind.SessionOpen,
            SonioxTranscriptionUpdateKind.TextUpdating => SpeechToTextResponseUpdateKind.TextUpdating,
            SonioxTranscriptionUpdateKind.TextUpdated => SpeechToTextResponseUpdateKind.TextUpdated,
            SonioxTranscriptionUpdateKind.SessionClose => SpeechToTextResponseUpdateKind.SessionClose,
            _ => SpeechToTextResponseUpdateKind.Error,
        };
        meaiUpdate.ResponseId = update.ResponseId;
        meaiUpdate.ModelId = update.ModelId;
        meaiUpdate.RawRepresentation = update.RawRepresentation;
        meaiUpdate.StartTime = update.StartTime;
        meaiUpdate.EndTime = update.EndTime;

        if (update.Kind is SonioxTranscriptionUpdateKind.TextUpdating or SonioxTranscriptionUpdateKind.TextUpdated)
        {
            meaiUpdate.AdditionalProperties = new AdditionalPropertiesDictionary
            {
                [SonioxSpeechToTextPropertyNames.Tokens] = update.Tokens.ToList(),
            };

            if (update.Speakers.Count > 0)
            {
                meaiUpdate.AdditionalProperties[SonioxSpeechToTextPropertyNames.Speakers] = update.Speakers.ToArray();
            }

            if (update.Languages.Count > 0)
            {
                meaiUpdate.AdditionalProperties[SonioxSpeechToTextPropertyNames.Languages] = update.Languages.ToArray();
            }

            if (update.FinalAudioProcessedMs is int finalAudioValue)
            {
                meaiUpdate.AdditionalProperties[SonioxSpeechToTextPropertyNames.FinalAudioProcessedMs] = finalAudioValue;
            }

            if (update.TotalAudioProcessedMs is int totalAudioValue)
            {
                meaiUpdate.AdditionalProperties[SonioxSpeechToTextPropertyNames.TotalAudioProcessedMs] = totalAudioValue;
            }
        }

        return meaiUpdate;
    }

    /// <summary>
    /// Parses one Soniox real-time server frame into a native update.
    /// <para>
    /// Frames look like <c>{"tokens":[...],"final_audio_proc_ms":...,"total_audio_proc_ms":...,"finished":bool}</c>.
    /// Tokens carry <c>is_final</c>; final tokens are concatenated into a
    /// <c>TextUpdated</c> update, otherwise non-final ones into a
    /// <c>TextUpdating</c> update. Error frames yield an
    /// <see cref="SonioxTranscriptionUpdateKind.Error"/> update instead of throwing.
    /// </para>
    /// </summary>
    public static SonioxTranscriptionUpdate? ParseRealtimeFrame(
        string json,
        string? responseId,
        string? modelId,
        out bool finished)
    {
        ArgumentNullException.ThrowIfNull(json);

        finished = false;

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (root.TryGetProperty("error_code", out var errCode))
        {
            int code = errCode.ValueKind == JsonValueKind.Number ? errCode.GetInt32() : 0;
            string message = root.TryGetProperty("error_message", out var em) && em.ValueKind == JsonValueKind.String
                ? em.GetString() ?? string.Empty
                : string.Empty;
            return new SonioxTranscriptionUpdate
            {
                Kind = SonioxTranscriptionUpdateKind.Error,
                ResponseId = responseId,
                ModelId = modelId,
                ErrorCode = code,
                ErrorMessage = message,
                RawRepresentation = json,
            };
        }

        if (root.TryGetProperty("finished", out var finProp) && finProp.ValueKind == JsonValueKind.True)
        {
            finished = true;
        }

        if (!root.TryGetProperty("tokens", out var tokensEl) || tokensEl.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        var tokens = new List<SonioxRealtimeToken>();
        foreach (var token in tokensEl.EnumerateArray())
        {
            tokens.Add(ParseToken(token));
        }

        return CreateUpdate(
            tokens,
            responseId,
            modelId,
            json,
            TryGetInt(root, SonioxSpeechToTextPropertyNames.FinalAudioProcessedMs),
            TryGetInt(root, SonioxSpeechToTextPropertyNames.TotalAudioProcessedMs));
    }

    /// <summary>
    /// Parses one Soniox real-time server frame and maps it to a MEAI
    /// <see cref="SpeechToTextResponseUpdate"/>. Error frames throw
    /// <see cref="InvalidOperationException"/>.
    /// </summary>
    [System.CLSCompliant(false)]
    public static SpeechToTextResponseUpdate? ParseServerFrame(
        string json,
        string? responseId,
        out bool finished)
    {
        var update = ParseRealtimeFrame(json, responseId, modelId: null, out finished);

        if (update is { Kind: SonioxTranscriptionUpdateKind.Error })
        {
            throw new InvalidOperationException(
                $"Soniox WebSocket error {update.ErrorCode}: {update.ErrorMessage}");
        }

        return update is null ? null : ToMeaiUpdate(update);
    }

    private static SonioxTranscriptionUpdate? ParseRealtimeResultFrame(
        Realtime.RealtimeResult frame,
        string? responseId,
        string? modelId,
        out bool finished)
    {
        ArgumentNullException.ThrowIfNull(frame);

        finished = frame.Finished == true;

        if (frame.Tokens is not { Count: > 0 } tokens)
        {
            return null;
        }

        return CreateUpdate(
            tokens.Select(static token => ParseToken(token)).ToList(),
            responseId,
            modelId,
            frame,
            frame.FinalAudioProcMs,
            frame.TotalAudioProcMs);
    }

    private static SonioxTranscriptionUpdate? CreateUpdate(
        IReadOnlyList<SonioxRealtimeToken> tokens,
        string? responseId,
        string? modelId,
        object rawRepresentation,
        int? finalAudioProcessedMs,
        int? totalAudioProcessedMs)
    {
        var finalText = new StringBuilder();
        var interimText = new StringBuilder();
        var finalTokens = new List<SonioxRealtimeToken>();
        var interimTokens = new List<SonioxRealtimeToken>();
        foreach (var token in tokens)
        {
            if (token.IsFinal)
            {
                finalText.Append(token.Text);
                finalTokens.Add(token);
            }
            else
            {
                interimText.Append(token.Text);
                interimTokens.Add(token);
            }
        }

        if (finalText.Length > 0)
        {
            return CreateTextUpdate(
                finalText.ToString(),
                SonioxTranscriptionUpdateKind.TextUpdated,
                responseId,
                modelId,
                rawRepresentation,
                finalAudioProcessedMs,
                totalAudioProcessedMs,
                finalTokens);
        }

        if (interimText.Length > 0)
        {
            return CreateTextUpdate(
                interimText.ToString(),
                SonioxTranscriptionUpdateKind.TextUpdating,
                responseId,
                modelId,
                rawRepresentation,
                finalAudioProcessedMs,
                totalAudioProcessedMs,
                interimTokens);
        }

        return null;
    }

    private static SonioxTranscriptionUpdate CreateTextUpdate(
        string text,
        SonioxTranscriptionUpdateKind kind,
        string? responseId,
        string? modelId,
        object rawRepresentation,
        int? finalAudioProcessedMs,
        int? totalAudioProcessedMs,
        IReadOnlyList<SonioxRealtimeToken> tokens)
    {
        SonioxRealtimeToken[] tokenArray = tokens.ToArray();

        return new SonioxTranscriptionUpdate
        {
            Kind = kind,
            Text = text,
            ResponseId = responseId,
            ModelId = modelId,
            RawRepresentation = rawRepresentation,
            StartTime = tokens.Where(static token => token.StartMs is not null).Select(static token => TimeSpan.FromMilliseconds(token.StartMs!.Value)).DefaultIfEmpty().Min(),
            EndTime = tokens.Where(static token => token.EndMs is not null).Select(static token => TimeSpan.FromMilliseconds(token.EndMs!.Value)).DefaultIfEmpty().Max(),
            Tokens = tokenArray,
            Speakers = DistinctSpeakers(tokenArray),
            Languages = DistinctLanguages(tokenArray),
            FinalAudioProcessedMs = finalAudioProcessedMs,
            TotalAudioProcessedMs = totalAudioProcessedMs,
        };
    }

    private static string[] DistinctSpeakers(IReadOnlyList<SonioxRealtimeToken> tokens) =>
        tokens
            .Select(static token => token.Speaker)
            .Where(static speaker => !string.IsNullOrWhiteSpace(speaker))
            .Distinct(StringComparer.Ordinal)
            .Select(static speaker => speaker!)
            .ToArray();

    private static string[] DistinctLanguages(IReadOnlyList<SonioxRealtimeToken> tokens) =>
        tokens
            .Select(static token => token.Language)
            .Where(static language => !string.IsNullOrWhiteSpace(language))
            .Distinct(StringComparer.Ordinal)
            .Select(static language => language!)
            .ToArray();

    private static SonioxRealtimeToken ParseToken(JsonElement token)
    {
        return new SonioxRealtimeToken(
            Text: TryGetString(token, "text") ?? string.Empty,
            StartMs: TryGetInt(token, "start_ms"),
            EndMs: TryGetInt(token, "end_ms"),
            Confidence: TryGetDouble(token, "confidence"),
            Speaker: TryGetString(token, "speaker"),
            Language: TryGetString(token, "language"),
            IsAudioEvent: TryGetBool(token, "is_audio_event"),
            TranslationStatus: TryGetString(token, "translation_status"),
            IsFinal: TryGetBool(token, "is_final") == true);
    }

    private static SonioxRealtimeToken ParseToken(Realtime.RealtimeToken token)
    {
        return new SonioxRealtimeToken(
            Text: token.Text ?? string.Empty,
            StartMs: token.StartMs,
            EndMs: token.EndMs,
            Confidence: token.Confidence,
            Speaker: token.Speaker,
            Language: token.Language,
            IsAudioEvent: token.IsAudioEvent,
            TranslationStatus: token.TranslationStatus,
            IsFinal: token.IsFinal == true);
    }

    private static string? TryGetString(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;
    }

    private static int? TryGetInt(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.Number && property.TryGetInt32(out var value)
            ? value
            : null;
    }

    private static double? TryGetDouble(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.Number && property.TryGetDouble(out var value)
            ? value
            : null;
    }

    private static bool? TryGetBool(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        return property.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => null,
        };
    }
}
