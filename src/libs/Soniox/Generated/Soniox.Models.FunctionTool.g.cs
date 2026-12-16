
#nullable enable

namespace Soniox
{
    /// <summary>
    /// A tool that the connected client runs. When Omnio calls the tool, the WebSocket server sends a `tool_call` message, and the client must answer with a `tool_result` message. If the client does not answer within `timeout_seconds`, the WebSocket server sends `tool_cancel`, and ends the call as failed.<br/>
    /// The name of a tool must not start with `snx_`, in any case. `parameters` must be nested at most 64 levels deep, and must not contain NaN or Infinity.
    /// </summary>
    public sealed partial class FunctionTool
    {
        /// <summary>
        /// Name of the tool, unique within the interaction: letters, digits, `_`, `.` and `-`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Description that informs Omnio what the tool does and when to use it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// JSON Schema of the arguments of the tool, up to 12,000 characters when serialized.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Parameters { get; set; }

        /// <summary>
        /// The type of the tool, `function`.
        /// </summary>
        /// <default>"function"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "function";

        /// <summary>
        /// Time that the client has to answer a call with `tool_result`, in seconds.<br/>
        /// Default Value: 60
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionTool" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the tool, unique within the interaction: letters, digits, `_`, `.` and `-`.
        /// </param>
        /// <param name="description">
        /// Description that informs Omnio what the tool does and when to use it.
        /// </param>
        /// <param name="parameters">
        /// JSON Schema of the arguments of the tool, up to 12,000 characters when serialized.
        /// </param>
        /// <param name="timeoutSeconds">
        /// Time that the client has to answer a call with `tool_result`, in seconds.<br/>
        /// Default Value: 60
        /// </param>
        /// <param name="type">
        /// The type of the tool, `function`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FunctionTool(
            string name,
            string description,
            object parameters,
            int? timeoutSeconds,
            string type = "function")
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Parameters = parameters ?? throw new global::System.ArgumentNullException(nameof(parameters));
            this.Type = type;
            this.TimeoutSeconds = timeoutSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionTool" /> class.
        /// </summary>
        public FunctionTool()
        {
        }

    }
}