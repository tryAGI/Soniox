#pragma warning disable MEAI001 // MEAI speech-to-text abstractions are preview-gated.

using System.Net;
using System.Text;
using System.Text.Json;
using Meai = Microsoft.Extensions.AI;

namespace Soniox.IntegrationTests;

public partial class Tests
{
    private const string FakeFileId = "11111111-1111-1111-1111-111111111111";
    private const string FakeTranscriptionId = "22222222-2222-2222-2222-222222222222";

    private sealed class FakeSonioxHandler : HttpMessageHandler
    {
        public List<(string Method, string Path, string Body, string? Authorization)> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string body = request.Content is null
                ? string.Empty
                : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add((
                request.Method.Method,
                request.RequestUri!.AbsolutePath,
                body,
                request.Headers.Authorization?.ToString()));

            string json = (request.Method.Method, request.RequestUri.AbsolutePath) switch
            {
                ("POST", "/v1/files") => $$"""
                    {"id":"{{FakeFileId}}","filename":"a.wav","size":3,"created_at":"2026-01-01T00:00:00Z"}
                    """,
                ("POST", "/v1/transcriptions") => TranscriptionJson("queued", audioDurationMs: null),
                ("GET", $"/v1/transcriptions/{FakeTranscriptionId}") => TranscriptionJson("completed", audioDurationMs: 1500),
                ("GET", $"/v1/transcriptions/{FakeTranscriptionId}/transcript") => $$"""
                    {
                      "id": "{{FakeTranscriptionId}}",
                      "text": "привет мир",
                      "tokens": [
                        {"text":"привет","start_ms":0,"end_ms":500,"confidence":0.97,"speaker":"speaker_0","language":"ru"},
                        {"text":" мир","start_ms":500,"end_ms":1500,"confidence":0.9,"speaker":"speaker_0","language":"ru","is_audio_event":false,"translation_status":"none"}
                      ]
                    }
                    """,
                _ => throw new InvalidOperationException($"Unexpected request {request.Method} {request.RequestUri}"),
            };

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
        }

        private static string TranscriptionJson(string status, int? audioDurationMs) => $$"""
            {
              "id": "{{FakeTranscriptionId}}",
              "status": "{{status}}",
              "created_at": "2026-01-01T00:00:00Z",
              "model": "stt-async-v5",
              "file_id": "{{FakeFileId}}",
              "filename": "a.wav",
              "language_hints": ["ru", "en"],
              "enable_speaker_diarization": false,
              "enable_language_identification": false,
              "audio_duration_ms": {{(audioDurationMs?.ToString() ?? "null")}}
            }
            """;
    }

    private static SonioxClient CreateFakeClient(FakeSonioxHandler handler) =>
        new("test-key", new HttpClient(handler), new Uri("https://api.soniox.com/"));

    [TestMethod]
    public async Task NativeTranscribeAsync_UploadsCreatesPollsAndMapsResult()
    {
        var handler = new FakeSonioxHandler();
        using var client = CreateFakeClient(handler);
        using var audio = new MemoryStream([1, 2, 3]);

        var result = await client.TranscribeAsync(
            audio,
            new SonioxTranscriptionOptions
            {
                ModelId = "stt-async-v5",
                LanguageHints = ["ru", "en"],
                Filename = "a.wav",
            });

        handler.Requests.Select(static r => $"{r.Method} {r.Path}").Should().Equal(
            "POST /v1/files",
            "POST /v1/transcriptions",
            $"GET /v1/transcriptions/{FakeTranscriptionId}",
            $"GET /v1/transcriptions/{FakeTranscriptionId}/transcript");
        handler.Requests.Should().OnlyContain(static r => r.Authorization == "Bearer test-key");
        handler.Requests[0].Body.Should().Contain("a.wav");

        using var createDoc = JsonDocument.Parse(handler.Requests[1].Body);
        createDoc.RootElement.GetProperty("model").GetString().Should().Be("stt-async-v5");
        createDoc.RootElement.GetProperty("file_id").GetString().Should().Be(FakeFileId);
        createDoc.RootElement.GetProperty("language_hints")
            .EnumerateArray().Select(static e => e.GetString()).Should().Equal("ru", "en");

        result.Text.Should().Be("привет мир");
        result.ResponseId.Should().Be(FakeTranscriptionId);
        result.ModelId.Should().Be("stt-async-v5");
        result.StartTime.Should().Be(TimeSpan.Zero);
        result.EndTime.Should().Be(TimeSpan.FromMilliseconds(1500));
        result.RawRepresentation.Should().BeOfType<TranscriptionTranscript>();
        result.Tokens.Should().HaveCount(2);
        result.Tokens[0].Text.Should().Be("привет");
        result.Tokens[0].IsFinal.Should().BeTrue();
        result.Tokens[0].Speaker.Should().Be("speaker_0");
        result.Tokens[1].TranslationStatus.Should().Be("none");
        result.Speakers.Should().Equal("speaker_0");
        result.Languages.Should().Equal("ru");
    }

    [TestMethod]
    public async Task MeaiGetTextAsync_DelegatesToNativeAndKeepsTokensProperty()
    {
        var handler = new FakeSonioxHandler();
        using var client = CreateFakeClient(handler);
        Meai.ISpeechToTextClient speechClient = client;
        using var audio = new MemoryStream([1, 2, 3]);

        var response = await speechClient.GetTextAsync(
            audio,
            new Meai.SpeechToTextOptions
            {
                ModelId = "stt-async-v5",
                SpeechLanguage = "ru",
                AdditionalProperties = new Meai.AdditionalPropertiesDictionary
                {
                    ["filename"] = "a.wav",
                },
            });

        response.Text.Should().Be("привет мир");
        response.ResponseId.Should().Be(FakeTranscriptionId);
        response.ModelId.Should().Be("stt-async-v5");
        response.StartTime.Should().Be(TimeSpan.Zero);
        response.EndTime.Should().Be(TimeSpan.FromMilliseconds(1500));
        response.RawRepresentation.Should().BeOfType<TranscriptionTranscript>();
        var tokens = response.AdditionalProperties![SonioxSpeechToTextPropertyNames.Tokens]
            .Should().BeOfType<SonioxRealtimeToken[]>().Which;
        tokens.Should().HaveCount(2);

        using var createDoc = JsonDocument.Parse(handler.Requests[1].Body);
        createDoc.RootElement.GetProperty("language_hints")
            .EnumerateArray().Select(static e => e.GetString()).Should().Equal("ru");
    }

    [TestMethod]
    public void NativeStreamingOptions_MapToRealtimeConfig()
    {
        var config = SonioxClient.CreateRealtimeConfig(
            new SonioxStreamingTranscriptionOptions
            {
                LanguageHints = ["ru", " ", "en"],
                AudioFormat = "pcm_s16le",
                SampleRate = 16000,
                NumChannels = 1,
                LanguageHintsStrict = true,
                EnableSpeakerDiarization = true,
                EnableLanguageIdentification = true,
                EnableEndpointDetection = true,
                MaxEndpointDelayMs = 2000,
                EndpointSensitivity = 0.5,
                EndpointLatencyAdjustmentLevel = 2,
                ClientReferenceId = "ref-1",
            },
            SonioxClient.DefaultRealtimeModel);

        string json = JsonSerializer.Serialize(
            config,
            typeof(Realtime.RealtimeConfig),
            Realtime.RealtimeSourceGenerationContext.Default);

        json.Should().Contain("\"model\":\"stt-rt-v5\"");
        json.Should().Contain("\"audio_format\":\"pcm_s16le\"");
        json.Should().Contain("\"sample_rate\":16000");
        json.Should().Contain("\"num_channels\":1");
        json.Should().Contain("\"language_hints\":[\"ru\",\"en\"]");
        json.Should().Contain("\"language_hints_strict\":true");
        json.Should().Contain("\"enable_speaker_diarization\":true");
        json.Should().Contain("\"enable_language_identification\":true");
        json.Should().Contain("\"enable_endpoint_detection\":true");
        json.Should().Contain("\"max_endpoint_delay_ms\":2000");
        json.Should().Contain("\"endpoint_sensitivity\":0.5");
        json.Should().Contain("\"endpoint_latency_adjustment_level\":2");
        json.Should().Contain("\"client_reference_id\":\"ref-1\"");
        json.Should().NotContain("api_key");

        // Language falls back to a single hint; audio format defaults to auto.
        var fallback = SonioxClient.CreateRealtimeConfig(
            new SonioxStreamingTranscriptionOptions { Language = "ru" },
            "m");
        fallback.AudioFormat.Should().Be("auto");
        fallback.LanguageHints.Should().Equal("ru");
    }

    [TestMethod]
    public void MeaiStreamingOptions_MapToNativeOptions()
    {
        var native = SonioxClient.ToNativeStreamingTranscriptionOptions(
            new Meai.SpeechToTextOptions
            {
                ModelId = "stt-rt-v5",
                SpeechLanguage = "ru",
                AdditionalProperties = new Meai.AdditionalPropertiesDictionary
                {
                    [SonioxSpeechToTextPropertyNames.AudioFormat] = "pcm_s16le",
                    [SonioxSpeechToTextPropertyNames.SampleRate] = 16000,
                    [SonioxSpeechToTextPropertyNames.NumChannels] = 2,
                    [SonioxSpeechToTextPropertyNames.LanguageHints] = new[] { "ru", "en" },
                    [SonioxSpeechToTextPropertyNames.LanguageHintsStrict] = true,
                    [SonioxSpeechToTextPropertyNames.EnableSpeakerDiarization] = true,
                    [SonioxSpeechToTextPropertyNames.EnableLanguageIdentification] = true,
                    [SonioxSpeechToTextPropertyNames.EnableEndpointDetection] = true,
                    [SonioxSpeechToTextPropertyNames.MaxEndpointDelayMs] = 2000,
                    [SonioxSpeechToTextPropertyNames.EndpointSensitivity] = 0.5,
                    [SonioxSpeechToTextPropertyNames.EndpointLatencyAdjustmentLevel] = 2,
                    [SonioxSpeechToTextPropertyNames.ClientReferenceId] = "ref-1",
                },
            });

        native.ModelId.Should().Be("stt-rt-v5");
        native.Language.Should().Be("ru");
        native.AudioFormat.Should().Be("pcm_s16le");
        native.SampleRate.Should().Be(16000);
        native.NumChannels.Should().Be(2);
        native.LanguageHints.Should().Equal("ru", "en");
        native.LanguageHintsStrict.Should().BeTrue();
        native.EnableSpeakerDiarization.Should().BeTrue();
        native.EnableLanguageIdentification.Should().BeTrue();
        native.EnableEndpointDetection.Should().BeTrue();
        native.MaxEndpointDelayMs.Should().Be(2000);
        native.EndpointSensitivity.Should().Be(0.5);
        native.EndpointLatencyAdjustmentLevel.Should().Be(2);
        native.ClientReferenceId.Should().Be("ref-1");
    }

    [TestMethod]
    public void ParseRealtimeFrame_MapsInterimFinalErrorAndFinished()
    {
        var interim = SonioxClient.ParseRealtimeFrame(
            """{"tokens":[{"text":"при","start_ms":10,"end_ms":100,"is_final":false}],"final_audio_proc_ms":0,"total_audio_proc_ms":120,"finished":false}""",
            responseId: "resp",
            modelId: "stt-rt-v5",
            out bool interimFinished);

        interimFinished.Should().BeFalse();
        interim!.Kind.Should().Be(SonioxTranscriptionUpdateKind.TextUpdating);
        interim.Text.Should().Be("при");
        interim.ResponseId.Should().Be("resp");
        interim.ModelId.Should().Be("stt-rt-v5");
        interim.StartTime.Should().Be(TimeSpan.FromMilliseconds(10));
        interim.EndTime.Should().Be(TimeSpan.FromMilliseconds(100));
        interim.Tokens.Should().ContainSingle().Which.IsFinal.Should().BeFalse();
        interim.FinalAudioProcessedMs.Should().Be(0);
        interim.TotalAudioProcessedMs.Should().Be(120);

        var final = SonioxClient.ParseRealtimeFrame(
            """{"tokens":[{"text":"привет","start_ms":10,"end_ms":320,"confidence":0.97,"speaker":"speaker_0","language":"ru","is_final":true}],"final_audio_proc_ms":320,"total_audio_proc_ms":400,"finished":true}""",
            responseId: "resp",
            modelId: "stt-rt-v5",
            out bool finalFinished);

        finalFinished.Should().BeTrue();
        final!.Kind.Should().Be(SonioxTranscriptionUpdateKind.TextUpdated);
        final.Tokens.Should().ContainSingle().Which.Speaker.Should().Be("speaker_0");
        final.Speakers.Should().Equal("speaker_0");
        final.Languages.Should().Equal("ru");
        final.RawRepresentation.Should().BeOfType<string>();

        var error = SonioxClient.ParseRealtimeFrame(
            """{"error_code":401,"error_message":"bad key"}""",
            responseId: "resp",
            modelId: "stt-rt-v5",
            out bool errorFinished);

        errorFinished.Should().BeFalse();
        error!.Kind.Should().Be(SonioxTranscriptionUpdateKind.Error);
        error.ErrorCode.Should().Be(401);
        error.ErrorMessage.Should().Be("bad key");
        error.Tokens.Should().BeEmpty();

        var empty = SonioxClient.ParseRealtimeFrame(
            """{"tokens":[],"finished":true}""",
            responseId: "resp",
            modelId: null,
            out bool emptyFinished);
        empty.Should().BeNull();
        emptyFinished.Should().BeTrue();
    }

    [TestMethod]
    public void ParseServerFrame_KeepsMeaiShapeAndThrowsOnError()
    {
        var update = SonioxClient.ParseServerFrame(
            """{"tokens":[{"text":"привет","start_ms":10,"end_ms":320,"speaker":"speaker_0","language":"ru","is_final":true}],"final_audio_proc_ms":320,"total_audio_proc_ms":400,"finished":false}""",
            responseId: "resp",
            out _);

        update!.Kind.Should().Be(Meai.SpeechToTextResponseUpdateKind.TextUpdated);
        update.Text.Should().Be("привет");
        var tokens = update.AdditionalProperties![SonioxSpeechToTextPropertyNames.Tokens]
            .Should().BeOfType<List<SonioxRealtimeToken>>().Which;
        tokens.Should().ContainSingle();
        update.AdditionalProperties[SonioxSpeechToTextPropertyNames.Speakers]
            .Should().BeOfType<string[]>().Which.Should().Equal("speaker_0");
        update.AdditionalProperties[SonioxSpeechToTextPropertyNames.Languages]
            .Should().BeOfType<string[]>().Which.Should().Equal("ru");
        update.AdditionalProperties[SonioxSpeechToTextPropertyNames.FinalAudioProcessedMs].Should().Be(320);
        update.AdditionalProperties[SonioxSpeechToTextPropertyNames.TotalAudioProcessedMs].Should().Be(400);

        Action act = () => SonioxClient.ParseServerFrame(
            """{"error_code":401,"error_message":"bad key"}""",
            responseId: "resp",
            out _);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Soniox WebSocket error 401: bad key");
    }
}
