
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InteractionResponse
    {
        /// <summary>
        /// The ID of the interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interaction_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid InteractionId { get; set; }

        /// <summary>
        /// The interaction model that the interaction runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// The time when the server created the interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// The time when a client connected to the interaction. `null` if no client has connected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connected_at")]
        public global::System.DateTime? ConnectedAt { get; set; }

        /// <summary>
        /// The time when the interaction ended. `null` while the interaction is in progress.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended_at")]
        public global::System.DateTime? EndedAt { get; set; }

        /// <summary>
        /// The connected time of the interaction, in milliseconds, from `connected_at` to `ended_at`. See [Billing](https://docs.soniox.com/omnio/limits-and-quotas#billing). `null` until the interaction ends.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_ms")]
        public int? DurationMs { get; set; }

        /// <summary>
        /// The longest time that the interaction can stay connected, in milliseconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxDurationMs { get; set; }

        /// <summary>
        /// The status of the interaction.<br/>
        /// - `in_progress`: The interaction has not ended, including an interaction that is waiting for a client to connect.<br/>
        /// - `completed`: The interaction ended with the end reason `client_stop`, `client_disconnect`, `max_duration` or `context_limit_exceeded`.<br/>
        /// - `error`: The interaction ended with any other end reason, except `never_connected`.<br/>
        /// - `rejected`: No client connected to the interaction before `expires_at`, and the interaction ended with the end reason `never_connected`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.InteractionStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Soniox.InteractionStatus Status { get; set; }

        /// <summary>
        /// The reason the interaction ended. `null` while the interaction is in progress.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_reason")]
        public global::Soniox.InteractionEndReason? EndReason { get; set; }

        /// <summary>
        /// A human-readable explanation of `end_reason`, or `null` if `end_reason` is sufficient. The text may change between releases.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_reason_message")]
        public string? EndReasonMessage { get; set; }

        /// <summary>
        /// The identifier that the client chose for the interaction, or `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_reference_id")]
        public string? ClientReferenceId { get; set; }

        /// <summary>
        /// The configuration that the interaction runs with, as the server stored it when it created the interaction. The configuration is not a copy of the request body that created the interaction.<br/>
        /// The configuration holds the fields of the create request that configure Omnio, such as `instructions`, `voice`, `recognition_context`, `language_hints`, `opening`, `tools`, `timezone`, the typing and event fields, and the audio fields. For each field that the client left out, the configuration holds the default value. For example, for a raw input format without `input_sample_rate`, the configuration holds `16000`. The configuration also holds `version`, a number that identifies the format of the stored configuration. Clients should ignore fields they do not recognize.<br/>
        /// The configuration does not hold `model`, `max_duration_ms` and `client_reference_id`, which the response returns as top-level fields, nor `connect_timeout_ms`, `history` and `initial_state`.<br/>
        /// The server masks the `url` and the value of each header of every `webhook` tool and `mcp` server, by replacing each with a run of `*` characters of the same length. The server keeps the names of the headers, and does not mask `function` tools.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Config { get; set; }

        /// <summary>
        /// The ID of the interaction that this interaction continues, if the client created this interaction by resuming another one. Otherwise `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resumed_from")]
        public global::System.Guid? ResumedFrom { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractionResponse" /> class.
        /// </summary>
        /// <param name="interactionId">
        /// The ID of the interaction.
        /// </param>
        /// <param name="model">
        /// The interaction model that the interaction runs.
        /// </param>
        /// <param name="createdAt">
        /// The time when the server created the interaction.
        /// </param>
        /// <param name="maxDurationMs">
        /// The longest time that the interaction can stay connected, in milliseconds.
        /// </param>
        /// <param name="status">
        /// The status of the interaction.<br/>
        /// - `in_progress`: The interaction has not ended, including an interaction that is waiting for a client to connect.<br/>
        /// - `completed`: The interaction ended with the end reason `client_stop`, `client_disconnect`, `max_duration` or `context_limit_exceeded`.<br/>
        /// - `error`: The interaction ended with any other end reason, except `never_connected`.<br/>
        /// - `rejected`: No client connected to the interaction before `expires_at`, and the interaction ended with the end reason `never_connected`.
        /// </param>
        /// <param name="config">
        /// The configuration that the interaction runs with, as the server stored it when it created the interaction. The configuration is not a copy of the request body that created the interaction.<br/>
        /// The configuration holds the fields of the create request that configure Omnio, such as `instructions`, `voice`, `recognition_context`, `language_hints`, `opening`, `tools`, `timezone`, the typing and event fields, and the audio fields. For each field that the client left out, the configuration holds the default value. For example, for a raw input format without `input_sample_rate`, the configuration holds `16000`. The configuration also holds `version`, a number that identifies the format of the stored configuration. Clients should ignore fields they do not recognize.<br/>
        /// The configuration does not hold `model`, `max_duration_ms` and `client_reference_id`, which the response returns as top-level fields, nor `connect_timeout_ms`, `history` and `initial_state`.<br/>
        /// The server masks the `url` and the value of each header of every `webhook` tool and `mcp` server, by replacing each with a run of `*` characters of the same length. The server keeps the names of the headers, and does not mask `function` tools.
        /// </param>
        /// <param name="connectedAt">
        /// The time when a client connected to the interaction. `null` if no client has connected.
        /// </param>
        /// <param name="endedAt">
        /// The time when the interaction ended. `null` while the interaction is in progress.
        /// </param>
        /// <param name="durationMs">
        /// The connected time of the interaction, in milliseconds, from `connected_at` to `ended_at`. See [Billing](https://docs.soniox.com/omnio/limits-and-quotas#billing). `null` until the interaction ends.
        /// </param>
        /// <param name="endReason">
        /// The reason the interaction ended. `null` while the interaction is in progress.
        /// </param>
        /// <param name="endReasonMessage">
        /// A human-readable explanation of `end_reason`, or `null` if `end_reason` is sufficient. The text may change between releases.
        /// </param>
        /// <param name="clientReferenceId">
        /// The identifier that the client chose for the interaction, or `null`.
        /// </param>
        /// <param name="resumedFrom">
        /// The ID of the interaction that this interaction continues, if the client created this interaction by resuming another one. Otherwise `null`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InteractionResponse(
            global::System.Guid interactionId,
            string model,
            global::System.DateTime createdAt,
            int maxDurationMs,
            global::Soniox.InteractionStatus status,
            object config,
            global::System.DateTime? connectedAt,
            global::System.DateTime? endedAt,
            int? durationMs,
            global::Soniox.InteractionEndReason? endReason,
            string? endReasonMessage,
            string? clientReferenceId,
            global::System.Guid? resumedFrom)
        {
            this.InteractionId = interactionId;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.CreatedAt = createdAt;
            this.ConnectedAt = connectedAt;
            this.EndedAt = endedAt;
            this.DurationMs = durationMs;
            this.MaxDurationMs = maxDurationMs;
            this.Status = status;
            this.EndReason = endReason;
            this.EndReasonMessage = endReasonMessage;
            this.ClientReferenceId = clientReferenceId;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
            this.ResumedFrom = resumedFrom;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractionResponse" /> class.
        /// </summary>
        public InteractionResponse()
        {
        }

    }
}