
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UsageLogEntry
    {
        /// <summary>
        /// Unique identifier of the request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uuid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Uuid { get; set; }

        /// <summary>
        /// Scope of the request (api / playground).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_scope")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RequestScope { get; set; }

        /// <summary>
        /// Client reference ID supplied on the original request. Empty string if none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_reference_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ClientReferenceId { get; set; }

        /// <summary>
        /// Model identifier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// When the request started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartTime { get; set; }

        /// <summary>
        /// When the request ended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime EndTime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_text_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputTextTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_audio_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputAudioTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_audio_duration_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputAudioDurationMs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_text_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OutputTextTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_audio_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OutputAudioTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_audio_duration_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OutputAudioDurationMs { get; set; }

        /// <summary>
        /// Billed duration of the request, in milliseconds, for models billed by duration (such as interaction models). `0` for other models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int DurationMs { get; set; }

        /// <summary>
        /// Input tokens from agent text sent to real-time Speech-to-Text. `0` when none was sent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_agent_text_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputAgentTextTokens { get; set; }

        /// <summary>
        /// Tokens of the recognition context of an interaction. Not included in `input_text_tokens`. `0` for a request that is not an interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_recognition_context_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputRecognitionContextTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CostUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InputCostUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_text_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InputTextCostUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_audio_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InputAudioCostUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OutputCostUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_text_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OutputTextCostUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_audio_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OutputAudioCostUsd { get; set; }

        /// <summary>
        /// Cost of the billed duration, in USD, for models billed by duration. `0` for other models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DurationCostUsd { get; set; }

        /// <summary>
        /// Cost of the agent text input tokens, in USD.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_agent_text_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InputAgentTextCostUsd { get; set; }

        /// <summary>
        /// Cost of the recognition context tokens, in USD. Part of `input_cost_usd`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_recognition_context_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InputRecognitionContextCostUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageLogEntry" /> class.
        /// </summary>
        /// <param name="uuid">
        /// Unique identifier of the request.
        /// </param>
        /// <param name="requestScope">
        /// Scope of the request (api / playground).
        /// </param>
        /// <param name="clientReferenceId">
        /// Client reference ID supplied on the original request. Empty string if none.
        /// </param>
        /// <param name="model">
        /// Model identifier.
        /// </param>
        /// <param name="startTime">
        /// When the request started.
        /// </param>
        /// <param name="endTime">
        /// When the request ended.
        /// </param>
        /// <param name="inputTextTokens"></param>
        /// <param name="inputAudioTokens"></param>
        /// <param name="inputAudioDurationMs"></param>
        /// <param name="outputTextTokens"></param>
        /// <param name="outputAudioTokens"></param>
        /// <param name="outputAudioDurationMs"></param>
        /// <param name="durationMs">
        /// Billed duration of the request, in milliseconds, for models billed by duration (such as interaction models). `0` for other models.
        /// </param>
        /// <param name="inputAgentTextTokens">
        /// Input tokens from agent text sent to real-time Speech-to-Text. `0` when none was sent.
        /// </param>
        /// <param name="inputRecognitionContextTokens">
        /// Tokens of the recognition context of an interaction. Not included in `input_text_tokens`. `0` for a request that is not an interaction.
        /// </param>
        /// <param name="costUsd"></param>
        /// <param name="inputCostUsd"></param>
        /// <param name="inputTextCostUsd"></param>
        /// <param name="inputAudioCostUsd"></param>
        /// <param name="outputCostUsd"></param>
        /// <param name="outputTextCostUsd"></param>
        /// <param name="outputAudioCostUsd"></param>
        /// <param name="durationCostUsd">
        /// Cost of the billed duration, in USD, for models billed by duration. `0` for other models.
        /// </param>
        /// <param name="inputAgentTextCostUsd">
        /// Cost of the agent text input tokens, in USD.
        /// </param>
        /// <param name="inputRecognitionContextCostUsd">
        /// Cost of the recognition context tokens, in USD. Part of `input_cost_usd`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageLogEntry(
            global::System.Guid uuid,
            string requestScope,
            string clientReferenceId,
            string model,
            global::System.DateTime startTime,
            global::System.DateTime endTime,
            int inputTextTokens,
            int inputAudioTokens,
            int inputAudioDurationMs,
            int outputTextTokens,
            int outputAudioTokens,
            int outputAudioDurationMs,
            int durationMs,
            int inputAgentTextTokens,
            int inputRecognitionContextTokens,
            string costUsd,
            string inputCostUsd,
            string inputTextCostUsd,
            string inputAudioCostUsd,
            string outputCostUsd,
            string outputTextCostUsd,
            string outputAudioCostUsd,
            string durationCostUsd,
            string inputAgentTextCostUsd,
            string inputRecognitionContextCostUsd)
        {
            this.Uuid = uuid;
            this.RequestScope = requestScope ?? throw new global::System.ArgumentNullException(nameof(requestScope));
            this.ClientReferenceId = clientReferenceId ?? throw new global::System.ArgumentNullException(nameof(clientReferenceId));
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.InputTextTokens = inputTextTokens;
            this.InputAudioTokens = inputAudioTokens;
            this.InputAudioDurationMs = inputAudioDurationMs;
            this.OutputTextTokens = outputTextTokens;
            this.OutputAudioTokens = outputAudioTokens;
            this.OutputAudioDurationMs = outputAudioDurationMs;
            this.DurationMs = durationMs;
            this.InputAgentTextTokens = inputAgentTextTokens;
            this.InputRecognitionContextTokens = inputRecognitionContextTokens;
            this.CostUsd = costUsd ?? throw new global::System.ArgumentNullException(nameof(costUsd));
            this.InputCostUsd = inputCostUsd ?? throw new global::System.ArgumentNullException(nameof(inputCostUsd));
            this.InputTextCostUsd = inputTextCostUsd ?? throw new global::System.ArgumentNullException(nameof(inputTextCostUsd));
            this.InputAudioCostUsd = inputAudioCostUsd ?? throw new global::System.ArgumentNullException(nameof(inputAudioCostUsd));
            this.OutputCostUsd = outputCostUsd ?? throw new global::System.ArgumentNullException(nameof(outputCostUsd));
            this.OutputTextCostUsd = outputTextCostUsd ?? throw new global::System.ArgumentNullException(nameof(outputTextCostUsd));
            this.OutputAudioCostUsd = outputAudioCostUsd ?? throw new global::System.ArgumentNullException(nameof(outputAudioCostUsd));
            this.DurationCostUsd = durationCostUsd ?? throw new global::System.ArgumentNullException(nameof(durationCostUsd));
            this.InputAgentTextCostUsd = inputAgentTextCostUsd ?? throw new global::System.ArgumentNullException(nameof(inputAgentTextCostUsd));
            this.InputRecognitionContextCostUsd = inputRecognitionContextCostUsd ?? throw new global::System.ArgumentNullException(nameof(inputRecognitionContextCostUsd));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageLogEntry" /> class.
        /// </summary>
        public UsageLogEntry()
        {
        }

    }
}