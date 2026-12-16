
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The outcome of a tool call.
    /// </summary>
    public sealed partial class TranscriptToolResult
    {
        /// <summary>
        /// Default Value: tool_result
        /// </summary>
        /// <default>"tool_result"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "tool_result";

        /// <summary>
        /// The ID of the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// The result of the tool, or the description of the error. Empty if the call was cancelled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Output { get; set; }

        /// <summary>
        /// `ok` if the call succeeded, `error` if the call failed, or `cancelled` if the call ended without a result, for example because the user interrupted Omnio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.TranscriptToolResultStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Soniox.TranscriptToolResultStatus Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptToolResult" /> class.
        /// </summary>
        /// <param name="callId">
        /// The ID of the call.
        /// </param>
        /// <param name="output">
        /// The result of the tool, or the description of the error. Empty if the call was cancelled.
        /// </param>
        /// <param name="status">
        /// `ok` if the call succeeded, `error` if the call failed, or `cancelled` if the call ended without a result, for example because the user interrupted Omnio.
        /// </param>
        /// <param name="type">
        /// Default Value: tool_result
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptToolResult(
            string callId,
            string output,
            global::Soniox.TranscriptToolResultStatus status,
            string type = "tool_result")
        {
            this.Type = type;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Output = output ?? throw new global::System.ArgumentNullException(nameof(output));
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptToolResult" /> class.
        /// </summary>
        public TranscriptToolResult()
        {
        }

    }
}