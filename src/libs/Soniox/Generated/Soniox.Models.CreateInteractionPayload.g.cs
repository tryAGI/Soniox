
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The configuration of the interaction. The WebSocket `create` message takes the same fields, except `connect_timeout_ms`. If a field is invalid, the server responds with `400` and the error type `invalid_request`, lists each problem in `validation_errors`, and does not create an interaction.
    /// </summary>
    public sealed partial class CreateInteractionPayload
    {
        /// <summary>
        /// Instructions that define Omnio's role, behavior, business rules and procedures. The tool definitions count toward the same maximum length. See [Instructions](https://docs.soniox.com/omnio/instructions).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// Voice that Omnio speaks with: the `id` of a Soniox voice of the model, or the ID of a cloned voice of the project. See [Voices](https://docs.soniox.com/omnio/voices).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Voice { get; set; }

        /// <summary>
        /// Speaking speed, where 1 is the normal speed of the voice. Applies to the whole interaction. If not set, the default speed of the model is used. See [Speed](https://docs.soniox.com/omnio/voices#speed).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// Domain, names and terms that the user may say, to help Omnio recognize the speech of the user. Limited to the [maximum size of recognition context](https://docs.soniox.com/omnio/limits-and-quotas#max-recognition-context-size) of the model. See [Recognition context](https://docs.soniox.com/omnio/recognition-context).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recognition_context")]
        public global::Soniox.RecognitionContext? RecognitionContext { get; set; }

        /// <summary>
        /// Languages that the user is expected to speak, as codes from the `languages` of the model. Up to 20. Hints improve recognition and do not limit the languages that Omnio speaks. In a single-language interaction, only the initial language can be set. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_hints")]
        public global::System.Collections.Generic.IList<string>? LanguageHints { get; set; }

        /// <summary>
        /// Language that Omnio starts the interaction in, as a code from the `languages` of the model. If not set, the first language hint is used, or English if there are no hints. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_language")]
        public string? InitialLanguage { get; set; }

        /// <summary>
        /// When `true`, Omnio keeps the whole interaction in the initial language. When `false`, Omnio answers in the language that the user speaks. If not set, Omnio follows the language of the user, unless the model runs every interaction in a single language. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("single_language")]
        public bool? SingleLanguage { get; set; }

        /// <summary>
        /// The party that speaks first when the interaction starts. See [Opening](https://docs.soniox.com/omnio/opening).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("opening")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.InteractionOpeningJsonConverter))]
        public global::Soniox.InteractionOpening? Opening { get; set; }

        /// <summary>
        /// Tools that Omnio can call: `function` tools, which the connected client runs, and `webhook` tools and `mcp` servers, which Soniox calls over HTTPS. Up to 64 tools, including at most 8 MCP servers. The tool definitions share the 48,000-character limit with `instructions`. If the tools cannot be set up when the interaction starts, the interaction ends with `tool_setup_failed`. See [Tools](https://docs.soniox.com/omnio/tools) and [Limits &amp; quotas](https://docs.soniox.com/omnio/limits-and-quotas#max-tools).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Soniox.ToolsItem>? Tools { get; set; }

        /// <summary>
        /// IANA time zone of the user, for example `Europe/Ljubljana`, for the current date and local time. If not set, UTC is used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// When `true`, the user can type: the server accepts `user_text` messages. When `false`, the server rejects them with `user_text_rejected`.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("typing_enabled")]
        public bool? TypingEnabled { get; set; }

        /// <summary>
        /// When `true`, the server accepts `event` messages with the `source` `user`. When `false`, the server rejects them with `event_rejected`.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_events_enabled")]
        public bool? UserEventsEnabled { get; set; }

        /// <summary>
        /// When `true`, the server accepts `event` messages with the `source` `system`. When `false`, the server rejects them with `event_rejected`.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_events_enabled")]
        public bool? SystemEventsEnabled { get; set; }

        /// <summary>
        /// Format of the audio that the client sends. With `auto`, the container format is detected from the stream (aac, aiff, amr, asf, flac, mp3, ogg, wav, webm). The other values are raw encodings.<br/>
        /// Default Value: pcm_s16le
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_audio_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.CreateInteractionPayloadInputAudioFormatJsonConverter))]
        public global::Soniox.CreateInteractionPayloadInputAudioFormat? InputAudioFormat { get; set; }

        /// <summary>
        /// Sample rate of the audio that the client sends, in Hz, for raw formats. If not set, 16000. Leave unset with `auto`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_sample_rate")]
        public int? InputSampleRate { get; set; }

        /// <summary>
        /// Number of channels of the audio that the client sends, for raw formats: 1 or 2. Stereo is mixed down to mono. If not set, 1. Leave unset with `auto`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_num_channels")]
        public int? InputNumChannels { get; set; }

        /// <summary>
        /// Format of the audio of Omnio's output.<br/>
        /// Default Value: pcm_s16le
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_audio_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.CreateInteractionPayloadOutputAudioFormatJsonConverter))]
        public global::Soniox.CreateInteractionPayloadOutputAudioFormat? OutputAudioFormat { get; set; }

        /// <summary>
        /// Sample rate of the audio of Omnio's output, in Hz. If not set, 8000 for `mulaw` and `alaw`, and 24000 for the other formats. `mulaw` and `alaw` support only 8000, `flac`, `aac` and `mp3` do not support 8000, and `opus` does not support 44100. See [Audio formats](https://docs.soniox.com/omnio/audio-formats#omnios-speech).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_sample_rate")]
        public int? OutputSampleRate { get; set; }

        /// <summary>
        /// When `true`, `agent_output_audio` messages include per-character timestamps.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("return_timestamps")]
        public bool? ReturnTimestamps { get; set; }

        /// <summary>
        /// When `true`, Omnio removes background noise and the voices of other people from the audio of the user. If not set, the default of the model is used. Disable voice isolation when several people share one microphone and Omnio should hear every speaker, or when the application already cleans the audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_isolation_enabled")]
        public bool? VoiceIsolationEnabled { get; set; }

        /// <summary>
        /// When `true`, Omnio makes short sounds, such as "mhm", while the user speaks, to show that Omnio is listening. The parameter has no effect on a model that does not support these sounds. See [Backchannels](https://docs.soniox.com/omnio/playback-and-interruptions#backchannels).<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_backchannels_enabled")]
        public bool? AgentBackchannelsEnabled { get; set; }

        /// <summary>
        /// Transport that carries the audio of the interaction. With `websocket`, the client sends and receives the audio over `ws_url`. With `webrtc`, the client connects a WebRTC peer connection with `webrtc_url` and `ice_servers`, and the audio formats are fixed: `pcm_s16le` at 16000 Hz, mono, for the input, and at 48000 Hz for the output. See [WebRTC](https://docs.soniox.com/omnio/webrtc).<br/>
        /// Default Value: websocket
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transport")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.CreateInteractionPayloadTransportJsonConverter))]
        public global::Soniox.CreateInteractionPayloadTransport? Transport { get; set; }

        /// <summary>
        /// Interaction model, for example `omnio-v1`. See [Get interaction models](https://docs.soniox.com/api-reference/interactions/get_interaction_models).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Maximum time that the interaction can stay connected, in milliseconds. The interaction then ends with the end reason `max_duration`.<br/>
        /// Default Value: 3600000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_ms")]
        public int? MaxDurationMs { get; set; }

        /// <summary>
        /// Identifier that the client chooses for the interaction, such as the ID of a user, a ticket or a call. Up to the [maximum length of client reference ID](https://docs.soniox.com/omnio/limits-and-quotas#max-client-reference-id-length).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_reference_id")]
        public string? ClientReferenceId { get; set; }

        /// <summary>
        /// Earlier items of a conversation for Omnio to pick back up, in the shape of the items of the [transcript](https://docs.soniox.com/api-reference/interactions/get_interaction_transcript), so a transcript can be sent back unchanged. Up to 500 items and 50,000 characters. The items start the transcript of this interaction. See [Start from a history](https://docs.soniox.com/omnio/resume#start-from-a-history).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("history")]
        public global::System.Collections.Generic.IList<global::Soniox.HistoryVariant1Item>? History { get; set; }

        /// <summary>
        /// State of the application when the interaction starts, by name, such as the open page or the selected item. Up to 32 names of 1 to 64 letters, digits, `_`, `.` or `-`. Each value is text of up to 4,000 bytes, or `null` for a part of the application that no longer exists. Update the state later with `state` messages. See [State](https://docs.soniox.com/omnio/state).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_state")]
        public object? InitialState { get; set; }

        /// <summary>
        /// Time that a client has to connect to the interaction, in milliseconds. The temporary API key expires at the same time, returned as `expires_at`.<br/>
        /// Default Value: 60000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connect_timeout_ms")]
        public int? ConnectTimeoutMs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateInteractionPayload" /> class.
        /// </summary>
        /// <param name="instructions">
        /// Instructions that define Omnio's role, behavior, business rules and procedures. The tool definitions count toward the same maximum length. See [Instructions](https://docs.soniox.com/omnio/instructions).
        /// </param>
        /// <param name="voice">
        /// Voice that Omnio speaks with: the `id` of a Soniox voice of the model, or the ID of a cloned voice of the project. See [Voices](https://docs.soniox.com/omnio/voices).
        /// </param>
        /// <param name="model">
        /// Interaction model, for example `omnio-v1`. See [Get interaction models](https://docs.soniox.com/api-reference/interactions/get_interaction_models).
        /// </param>
        /// <param name="speed">
        /// Speaking speed, where 1 is the normal speed of the voice. Applies to the whole interaction. If not set, the default speed of the model is used. See [Speed](https://docs.soniox.com/omnio/voices#speed).
        /// </param>
        /// <param name="recognitionContext">
        /// Domain, names and terms that the user may say, to help Omnio recognize the speech of the user. Limited to the [maximum size of recognition context](https://docs.soniox.com/omnio/limits-and-quotas#max-recognition-context-size) of the model. See [Recognition context](https://docs.soniox.com/omnio/recognition-context).
        /// </param>
        /// <param name="languageHints">
        /// Languages that the user is expected to speak, as codes from the `languages` of the model. Up to 20. Hints improve recognition and do not limit the languages that Omnio speaks. In a single-language interaction, only the initial language can be set. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </param>
        /// <param name="initialLanguage">
        /// Language that Omnio starts the interaction in, as a code from the `languages` of the model. If not set, the first language hint is used, or English if there are no hints. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </param>
        /// <param name="singleLanguage">
        /// When `true`, Omnio keeps the whole interaction in the initial language. When `false`, Omnio answers in the language that the user speaks. If not set, Omnio follows the language of the user, unless the model runs every interaction in a single language. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </param>
        /// <param name="opening">
        /// The party that speaks first when the interaction starts. See [Opening](https://docs.soniox.com/omnio/opening).
        /// </param>
        /// <param name="tools">
        /// Tools that Omnio can call: `function` tools, which the connected client runs, and `webhook` tools and `mcp` servers, which Soniox calls over HTTPS. Up to 64 tools, including at most 8 MCP servers. The tool definitions share the 48,000-character limit with `instructions`. If the tools cannot be set up when the interaction starts, the interaction ends with `tool_setup_failed`. See [Tools](https://docs.soniox.com/omnio/tools) and [Limits &amp; quotas](https://docs.soniox.com/omnio/limits-and-quotas#max-tools).
        /// </param>
        /// <param name="timezone">
        /// IANA time zone of the user, for example `Europe/Ljubljana`, for the current date and local time. If not set, UTC is used.
        /// </param>
        /// <param name="typingEnabled">
        /// When `true`, the user can type: the server accepts `user_text` messages. When `false`, the server rejects them with `user_text_rejected`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="userEventsEnabled">
        /// When `true`, the server accepts `event` messages with the `source` `user`. When `false`, the server rejects them with `event_rejected`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="systemEventsEnabled">
        /// When `true`, the server accepts `event` messages with the `source` `system`. When `false`, the server rejects them with `event_rejected`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="inputAudioFormat">
        /// Format of the audio that the client sends. With `auto`, the container format is detected from the stream (aac, aiff, amr, asf, flac, mp3, ogg, wav, webm). The other values are raw encodings.<br/>
        /// Default Value: pcm_s16le
        /// </param>
        /// <param name="inputSampleRate">
        /// Sample rate of the audio that the client sends, in Hz, for raw formats. If not set, 16000. Leave unset with `auto`.
        /// </param>
        /// <param name="inputNumChannels">
        /// Number of channels of the audio that the client sends, for raw formats: 1 or 2. Stereo is mixed down to mono. If not set, 1. Leave unset with `auto`.
        /// </param>
        /// <param name="outputAudioFormat">
        /// Format of the audio of Omnio's output.<br/>
        /// Default Value: pcm_s16le
        /// </param>
        /// <param name="outputSampleRate">
        /// Sample rate of the audio of Omnio's output, in Hz. If not set, 8000 for `mulaw` and `alaw`, and 24000 for the other formats. `mulaw` and `alaw` support only 8000, `flac`, `aac` and `mp3` do not support 8000, and `opus` does not support 44100. See [Audio formats](https://docs.soniox.com/omnio/audio-formats#omnios-speech).
        /// </param>
        /// <param name="returnTimestamps">
        /// When `true`, `agent_output_audio` messages include per-character timestamps.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="voiceIsolationEnabled">
        /// When `true`, Omnio removes background noise and the voices of other people from the audio of the user. If not set, the default of the model is used. Disable voice isolation when several people share one microphone and Omnio should hear every speaker, or when the application already cleans the audio.
        /// </param>
        /// <param name="agentBackchannelsEnabled">
        /// When `true`, Omnio makes short sounds, such as "mhm", while the user speaks, to show that Omnio is listening. The parameter has no effect on a model that does not support these sounds. See [Backchannels](https://docs.soniox.com/omnio/playback-and-interruptions#backchannels).<br/>
        /// Default Value: true
        /// </param>
        /// <param name="transport">
        /// Transport that carries the audio of the interaction. With `websocket`, the client sends and receives the audio over `ws_url`. With `webrtc`, the client connects a WebRTC peer connection with `webrtc_url` and `ice_servers`, and the audio formats are fixed: `pcm_s16le` at 16000 Hz, mono, for the input, and at 48000 Hz for the output. See [WebRTC](https://docs.soniox.com/omnio/webrtc).<br/>
        /// Default Value: websocket
        /// </param>
        /// <param name="maxDurationMs">
        /// Maximum time that the interaction can stay connected, in milliseconds. The interaction then ends with the end reason `max_duration`.<br/>
        /// Default Value: 3600000
        /// </param>
        /// <param name="clientReferenceId">
        /// Identifier that the client chooses for the interaction, such as the ID of a user, a ticket or a call. Up to the [maximum length of client reference ID](https://docs.soniox.com/omnio/limits-and-quotas#max-client-reference-id-length).
        /// </param>
        /// <param name="history">
        /// Earlier items of a conversation for Omnio to pick back up, in the shape of the items of the [transcript](https://docs.soniox.com/api-reference/interactions/get_interaction_transcript), so a transcript can be sent back unchanged. Up to 500 items and 50,000 characters. The items start the transcript of this interaction. See [Start from a history](https://docs.soniox.com/omnio/resume#start-from-a-history).
        /// </param>
        /// <param name="initialState">
        /// State of the application when the interaction starts, by name, such as the open page or the selected item. Up to 32 names of 1 to 64 letters, digits, `_`, `.` or `-`. Each value is text of up to 4,000 bytes, or `null` for a part of the application that no longer exists. Update the state later with `state` messages. See [State](https://docs.soniox.com/omnio/state).
        /// </param>
        /// <param name="connectTimeoutMs">
        /// Time that a client has to connect to the interaction, in milliseconds. The temporary API key expires at the same time, returned as `expires_at`.<br/>
        /// Default Value: 60000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateInteractionPayload(
            string instructions,
            string voice,
            string model,
            double? speed,
            global::Soniox.RecognitionContext? recognitionContext,
            global::System.Collections.Generic.IList<string>? languageHints,
            string? initialLanguage,
            bool? singleLanguage,
            global::Soniox.InteractionOpening? opening,
            global::System.Collections.Generic.IList<global::Soniox.ToolsItem>? tools,
            string? timezone,
            bool? typingEnabled,
            bool? userEventsEnabled,
            bool? systemEventsEnabled,
            global::Soniox.CreateInteractionPayloadInputAudioFormat? inputAudioFormat,
            int? inputSampleRate,
            int? inputNumChannels,
            global::Soniox.CreateInteractionPayloadOutputAudioFormat? outputAudioFormat,
            int? outputSampleRate,
            bool? returnTimestamps,
            bool? voiceIsolationEnabled,
            bool? agentBackchannelsEnabled,
            global::Soniox.CreateInteractionPayloadTransport? transport,
            int? maxDurationMs,
            string? clientReferenceId,
            global::System.Collections.Generic.IList<global::Soniox.HistoryVariant1Item>? history,
            object? initialState,
            int? connectTimeoutMs)
        {
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Voice = voice ?? throw new global::System.ArgumentNullException(nameof(voice));
            this.Speed = speed;
            this.RecognitionContext = recognitionContext;
            this.LanguageHints = languageHints;
            this.InitialLanguage = initialLanguage;
            this.SingleLanguage = singleLanguage;
            this.Opening = opening;
            this.Tools = tools;
            this.Timezone = timezone;
            this.TypingEnabled = typingEnabled;
            this.UserEventsEnabled = userEventsEnabled;
            this.SystemEventsEnabled = systemEventsEnabled;
            this.InputAudioFormat = inputAudioFormat;
            this.InputSampleRate = inputSampleRate;
            this.InputNumChannels = inputNumChannels;
            this.OutputAudioFormat = outputAudioFormat;
            this.OutputSampleRate = outputSampleRate;
            this.ReturnTimestamps = returnTimestamps;
            this.VoiceIsolationEnabled = voiceIsolationEnabled;
            this.AgentBackchannelsEnabled = agentBackchannelsEnabled;
            this.Transport = transport;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.MaxDurationMs = maxDurationMs;
            this.ClientReferenceId = clientReferenceId;
            this.History = history;
            this.InitialState = initialState;
            this.ConnectTimeoutMs = connectTimeoutMs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateInteractionPayload" /> class.
        /// </summary>
        public CreateInteractionPayload()
        {
        }

    }
}