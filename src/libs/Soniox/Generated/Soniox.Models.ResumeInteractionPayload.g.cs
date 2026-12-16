
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The parameters of the new connection. If the client leaves out a field, or sets it to `null`, the new interaction keeps the value of the interaction it resumes. The exceptions are `max_duration_ms`, `client_reference_id`, `initial_state` and `connect_timeout_ms`, which the new interaction does not inherit.
    /// </summary>
    public sealed partial class ResumeInteractionPayload
    {
        /// <summary>
        /// The longest time that the interaction can stay connected, in milliseconds, from 1,000 to 7,200,000 (two hours). When the time runs out, the WebSocket server ends the interaction with the end reason `max_duration`. The new interaction does not inherit this value from the interaction it resumes.<br/>
        /// Default Value: 3600000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_ms")]
        public int? MaxDurationMs { get; set; }

        /// <summary>
        /// The party that speaks first when the new interaction starts. If the client sets `mode` to `agent` without `text`, Omnio picks the conversation back up. If the client leaves the field out, or sets it to `null`, the new interaction keeps the opening of the interaction it resumes. See [Opening](https://docs.soniox.com/omnio/opening).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("opening")]
        public global::Soniox.InteractionOpening? Opening { get; set; }

        /// <summary>
        /// The IANA time zone of the user, for example `Europe/Ljubljana`. Omnio knows the current date and the local time in this time zone. The server rejects an unknown time zone with the error type `invalid_request`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the time zone of the interaction it resumes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// How fast Omnio speaks in the new interaction, from 0.7 to 1.3, where 1 is the normal speed of the voice. The client cannot change the speed during the interaction. If the client leaves the field out, or sets it to `null`, the new interaction keeps the speed of the interaction it resumes. The server rejects a speed outside the range with the error type `invalid_request`. See [Speed](https://docs.soniox.com/omnio/voices#speed).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// If `true`, the WebSocket server accepts `user_text` messages with the text that the user types, and Omnio knows that the user can type. If `false`, the WebSocket server rejects each `user_text` message with `user_text_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("typing_enabled")]
        public bool? TypingEnabled { get; set; }

        /// <summary>
        /// If `true`, the WebSocket server accepts `event` messages with the `source` `user`, which report actions of the user other than speech. If `false`, the WebSocket server rejects these events with `event_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_events_enabled")]
        public bool? UserEventsEnabled { get; set; }

        /// <summary>
        /// If `true`, the WebSocket server accepts `event` messages with the `source` `system`, which report events that happen outside the conversation. If `false`, the WebSocket server rejects these events with `event_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_events_enabled")]
        public bool? SystemEventsEnabled { get; set; }

        /// <summary>
        /// An identifier that the client chooses for the interaction, such as the ID of a user, a ticket or a call. The identifier must not exceed the [maximum length of client reference ID](https://docs.soniox.com/omnio/limits-and-quotas#max-client-reference-id-length). If the identifier is longer, the server rejects the configuration with the error type `invalid_request`. The new interaction does not inherit this value from the interaction it resumes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_reference_id")]
        public string? ClientReferenceId { get; set; }

        /// <summary>
        /// The state of the application as the new interaction starts, as in [Create interaction](https://docs.soniox.com/api-reference/interactions/create_interaction). The new interaction does not inherit the state of the interaction it resumes, which describes the application at an earlier time. The client can set a name to `null` to inform Omnio that a part of the application that the earlier interaction showed no longer exists. See [State](https://docs.soniox.com/omnio/state#resumed-interactions).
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
        /// Initializes a new instance of the <see cref="ResumeInteractionPayload" /> class.
        /// </summary>
        /// <param name="maxDurationMs">
        /// The longest time that the interaction can stay connected, in milliseconds, from 1,000 to 7,200,000 (two hours). When the time runs out, the WebSocket server ends the interaction with the end reason `max_duration`. The new interaction does not inherit this value from the interaction it resumes.<br/>
        /// Default Value: 3600000
        /// </param>
        /// <param name="opening">
        /// The party that speaks first when the new interaction starts. If the client sets `mode` to `agent` without `text`, Omnio picks the conversation back up. If the client leaves the field out, or sets it to `null`, the new interaction keeps the opening of the interaction it resumes. See [Opening](https://docs.soniox.com/omnio/opening).
        /// </param>
        /// <param name="timezone">
        /// The IANA time zone of the user, for example `Europe/Ljubljana`. Omnio knows the current date and the local time in this time zone. The server rejects an unknown time zone with the error type `invalid_request`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the time zone of the interaction it resumes.
        /// </param>
        /// <param name="speed">
        /// How fast Omnio speaks in the new interaction, from 0.7 to 1.3, where 1 is the normal speed of the voice. The client cannot change the speed during the interaction. If the client leaves the field out, or sets it to `null`, the new interaction keeps the speed of the interaction it resumes. The server rejects a speed outside the range with the error type `invalid_request`. See [Speed](https://docs.soniox.com/omnio/voices#speed).
        /// </param>
        /// <param name="typingEnabled">
        /// If `true`, the WebSocket server accepts `user_text` messages with the text that the user types, and Omnio knows that the user can type. If `false`, the WebSocket server rejects each `user_text` message with `user_text_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </param>
        /// <param name="userEventsEnabled">
        /// If `true`, the WebSocket server accepts `event` messages with the `source` `user`, which report actions of the user other than speech. If `false`, the WebSocket server rejects these events with `event_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </param>
        /// <param name="systemEventsEnabled">
        /// If `true`, the WebSocket server accepts `event` messages with the `source` `system`, which report events that happen outside the conversation. If `false`, the WebSocket server rejects these events with `event_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </param>
        /// <param name="clientReferenceId">
        /// An identifier that the client chooses for the interaction, such as the ID of a user, a ticket or a call. The identifier must not exceed the [maximum length of client reference ID](https://docs.soniox.com/omnio/limits-and-quotas#max-client-reference-id-length). If the identifier is longer, the server rejects the configuration with the error type `invalid_request`. The new interaction does not inherit this value from the interaction it resumes.
        /// </param>
        /// <param name="initialState">
        /// The state of the application as the new interaction starts, as in [Create interaction](https://docs.soniox.com/api-reference/interactions/create_interaction). The new interaction does not inherit the state of the interaction it resumes, which describes the application at an earlier time. The client can set a name to `null` to inform Omnio that a part of the application that the earlier interaction showed no longer exists. See [State](https://docs.soniox.com/omnio/state#resumed-interactions).
        /// </param>
        /// <param name="connectTimeoutMs">
        /// Time that a client has to connect to the interaction, in milliseconds. The temporary API key expires at the same time, returned as `expires_at`.<br/>
        /// Default Value: 60000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResumeInteractionPayload(
            int? maxDurationMs,
            global::Soniox.InteractionOpening? opening,
            string? timezone,
            double? speed,
            bool? typingEnabled,
            bool? userEventsEnabled,
            bool? systemEventsEnabled,
            string? clientReferenceId,
            object? initialState,
            int? connectTimeoutMs)
        {
            this.MaxDurationMs = maxDurationMs;
            this.Opening = opening;
            this.Timezone = timezone;
            this.Speed = speed;
            this.TypingEnabled = typingEnabled;
            this.UserEventsEnabled = userEventsEnabled;
            this.SystemEventsEnabled = systemEventsEnabled;
            this.ClientReferenceId = clientReferenceId;
            this.InitialState = initialState;
            this.ConnectTimeoutMs = connectTimeoutMs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResumeInteractionPayload" /> class.
        /// </summary>
        public ResumeInteractionPayload()
        {
        }

    }
}