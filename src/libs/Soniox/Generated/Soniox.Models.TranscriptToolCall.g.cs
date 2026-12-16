
#nullable enable

namespace Soniox
{
    /// <summary>
    /// A call that Omnio made to a tool.
    /// </summary>
    public sealed partial class TranscriptToolCall
    {
        /// <summary>
        /// Default Value: tool_call
        /// </summary>
        /// <default>"tool_call"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "tool_call";

        /// <summary>
        /// The ID of the call, which pairs the call with its result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// The name of the tool. In a `history`, the name must not start with `snx_`, in any case.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The arguments of the call, as JSON text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arguments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Arguments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptToolCall" /> class.
        /// </summary>
        /// <param name="callId">
        /// The ID of the call, which pairs the call with its result.
        /// </param>
        /// <param name="name">
        /// The name of the tool. In a `history`, the name must not start with `snx_`, in any case.
        /// </param>
        /// <param name="arguments">
        /// The arguments of the call, as JSON text.
        /// </param>
        /// <param name="type">
        /// Default Value: tool_call
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptToolCall(
            string callId,
            string name,
            string arguments,
            string type = "tool_call")
        {
            this.Type = type;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Arguments = arguments ?? throw new global::System.ArgumentNullException(nameof(arguments));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptToolCall" /> class.
        /// </summary>
        public TranscriptToolCall()
        {
        }

    }
}