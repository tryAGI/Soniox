#nullable enable

using System.Runtime.CompilerServices;

// Test assembly is signed with the same key (see Soniox.IntegrationTests.csproj),
// so its public key matches the one below. Required for InternalsVisibleTo
// from a strong-named assembly.
[assembly: InternalsVisibleTo("Soniox.IntegrationTests, PublicKey=" +
    "0024000004800000940000000602000000240000525341310004000001000100A15C0239E6083B7F1E31B6B61BAC5E07E24A11B4E404D04247D9C19C423AF2CCB7695D3AB0CBC8F5FD2262ED133E2229EAEF079F4EB4305A9DE21D65C7B0E60988F418D85410A3F94D6BD6F05E35B477E3DBC165CBDB1C0F4891A0792D7C7A1155B46E4C8A43CF76836DD7C19870D6B86946156EBB2B96C7F5B8644A706C95D9")]

namespace Soniox;

/// <summary>
/// Native (non-MEAI) options for async batch transcription via
/// <see cref="SonioxClient.TranscribeAsync"/>.
/// </summary>
public sealed class SonioxTranscriptionOptions
{
    /// <summary>Model id. Defaults to <see cref="SonioxClient.DefaultAsyncModel"/> when null or empty.</summary>
    public string? ModelId { get; init; }

    /// <summary>
    /// Single expected language (for example <c>"ru"</c>). Sent as the sole
    /// <c>language_hints</c> entry unless <see cref="LanguageHints"/> is set.
    /// </summary>
    public string? Language { get; init; }

    /// <summary>Expected languages, sent as <c>language_hints</c>. Takes precedence over <see cref="Language"/>.</summary>
    public IReadOnlyList<string>? LanguageHints { get; init; }

    /// <summary>Upload filename. Defaults to a generated <c>audio-{guid}.bin</c> name.</summary>
    public string? Filename { get; init; }
}

/// <summary>
/// Native (non-MEAI) options for real-time streaming transcription via
/// <see cref="SonioxClient.TranscribeStreamingAsync"/>. Every property maps
/// to the same-named field of the WebSocket configuration frame.
/// </summary>
public sealed class SonioxStreamingTranscriptionOptions
{
    /// <summary>Model id. Defaults to <see cref="SonioxClient.DefaultRealtimeModel"/> when null or empty.</summary>
    public string? ModelId { get; init; }

    /// <summary>
    /// Single expected language. Used as the sole <c>language_hints</c> entry
    /// when <see cref="LanguageHints"/> is null or empty.
    /// </summary>
    public string? Language { get; init; }

    /// <summary>Expected languages (<c>language_hints</c>).</summary>
    public IReadOnlyList<string>? LanguageHints { get; init; }

    /// <summary>Audio format (<c>audio_format</c>). Defaults to <c>"auto"</c>.</summary>
    public string? AudioFormat { get; init; }

    /// <summary>Sample rate in Hz (<c>sample_rate</c>); required for raw PCM formats.</summary>
    public int? SampleRate { get; init; }

    /// <summary>Channel count (<c>num_channels</c>); required for raw PCM formats.</summary>
    public int? NumChannels { get; init; }

    /// <summary>Bias recognition more strongly toward the language hints (<c>language_hints_strict</c>).</summary>
    public bool? LanguageHintsStrict { get; init; }

    /// <summary>Identify speakers in token metadata (<c>enable_speaker_diarization</c>).</summary>
    public bool? EnableSpeakerDiarization { get; init; }

    /// <summary>Include detected language in token metadata (<c>enable_language_identification</c>).</summary>
    public bool? EnableLanguageIdentification { get; init; }

    /// <summary>Enable endpoint detection (<c>enable_endpoint_detection</c>).</summary>
    public bool? EnableEndpointDetection { get; init; }

    /// <summary>Maximum endpoint delay in milliseconds (<c>max_endpoint_delay_ms</c>).</summary>
    public int? MaxEndpointDelayMs { get; init; }

    /// <summary>Endpoint detection sensitivity (<c>endpoint_sensitivity</c>).</summary>
    public double? EndpointSensitivity { get; init; }

    /// <summary>Endpoint latency adjustment level (<c>endpoint_latency_adjustment_level</c>).</summary>
    public int? EndpointLatencyAdjustmentLevel { get; init; }

    /// <summary>Optional tracking identifier (<c>client_reference_id</c>).</summary>
    public string? ClientReferenceId { get; init; }
}

/// <summary>
/// Native (non-MEAI) result of async batch transcription.
/// </summary>
public sealed class SonioxTranscriptionResult
{
    /// <summary>Full transcript text.</summary>
    public required string Text { get; init; }

    /// <summary>Transcription job id.</summary>
    public string? ResponseId { get; init; }

    /// <summary>Model that produced the transcript, as reported by the job.</summary>
    public string? ModelId { get; init; }

    /// <summary>Start of the audio (always <see cref="TimeSpan.Zero"/> for batch).</summary>
    public TimeSpan? StartTime { get; init; }

    /// <summary>Audio duration when reported by the job, otherwise null.</summary>
    public TimeSpan? EndTime { get; init; }

    /// <summary>Per-token metadata; every token is final in batch results.</summary>
#pragma warning disable CA1819 // Array by design: matches the MEAI AdditionalProperties token payload type.
    public SonioxRealtimeToken[] Tokens { get; init; } = [];
#pragma warning restore CA1819

    /// <summary>Distinct non-empty speaker labels across <see cref="Tokens"/>.</summary>
    public IReadOnlyList<string> Speakers { get; init; } = [];

    /// <summary>Distinct non-empty language labels across <see cref="Tokens"/>.</summary>
    public IReadOnlyList<string> Languages { get; init; } = [];

    /// <summary>Raw transcript payload (<see cref="TranscriptionTranscript"/>) as returned by the API.</summary>
    public object? RawRepresentation { get; init; }
}

/// <summary>
/// Kind of a native streaming transcription update.
/// </summary>
public enum SonioxTranscriptionUpdateKind
{
    /// <summary>Session opened; emitted before any audio result.</summary>
    SessionOpen,

    /// <summary>Server reported an error; see ErrorCode/ErrorMessage. The session then closes.</summary>
    Error,

    /// <summary>Interim (non-final) token text.</summary>
    TextUpdating,

    /// <summary>Final token text.</summary>
    TextUpdated,

    /// <summary>Session closed; emitted after the final frame.</summary>
    SessionClose,
}

/// <summary>
/// Native (non-MEAI) streaming transcription update.
/// </summary>
public sealed class SonioxTranscriptionUpdate
{
    /// <summary>Update kind.</summary>
    public required SonioxTranscriptionUpdateKind Kind { get; init; }

    /// <summary>Concatenated token text for text updates; null for session/error updates.</summary>
    public string? Text { get; init; }

    /// <summary>Client-generated session id, stable across one streaming call.</summary>
    public string? ResponseId { get; init; }

    /// <summary>Model used for the session, when known.</summary>
    public string? ModelId { get; init; }

    /// <summary>Earliest token start for text updates (<see cref="TimeSpan.Zero"/> when tokens carry no start).</summary>
    public TimeSpan? StartTime { get; init; }

    /// <summary>Latest token end for text updates (<see cref="TimeSpan.Zero"/> when tokens carry no end).</summary>
    public TimeSpan? EndTime { get; init; }

    /// <summary>Tokens behind <see cref="Text"/> (final tokens for TextUpdated, interim for TextUpdating).</summary>
#pragma warning disable CA1819 // Array by design: matches the MEAI AdditionalProperties token payload type.
    public SonioxRealtimeToken[] Tokens { get; init; } = [];
#pragma warning restore CA1819

    /// <summary>Distinct non-empty speaker labels across <see cref="Tokens"/>.</summary>
    public IReadOnlyList<string> Speakers { get; init; } = [];

    /// <summary>Distinct non-empty language labels across <see cref="Tokens"/>.</summary>
    public IReadOnlyList<string> Languages { get; init; } = [];

    /// <summary>Server <c>final_audio_proc_ms</c> for the frame, when present.</summary>
    public int? FinalAudioProcessedMs { get; init; }

    /// <summary>Server <c>total_audio_proc_ms</c> for the frame, when present.</summary>
    public int? TotalAudioProcessedMs { get; init; }

    /// <summary>Server error code for <see cref="SonioxTranscriptionUpdateKind.Error"/> updates.</summary>
    public int? ErrorCode { get; init; }

    /// <summary>Server error message for <see cref="SonioxTranscriptionUpdateKind.Error"/> updates.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Raw frame: the parsed <see cref="Realtime.RealtimeResult"/>/<see cref="Realtime.RealtimeError"/>
    /// for live streaming, or the original JSON string for
    /// <see cref="SonioxClient.ParseRealtimeFrame"/>.
    /// </summary>
    public object? RawRepresentation { get; init; }
}
