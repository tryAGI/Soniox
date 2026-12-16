
#nullable enable

namespace Soniox
{
    /// <summary>
    /// A remote MCP server. When the interaction starts, the WebSocket server lists the tools of the MCP server with a `tools/list` request, and Omnio knows each tool as `{server_label}_{tool}`. The WebSocket server runs each call as a `tools/call` request, as for a webhook tool. If the WebSocket server cannot list the tools, or the MCP server does not list a tool of `allowed_tools`, the WebSocket server ends the interaction with the end reason `tool_setup_failed`.<br/>
    /// The label must not make the tool names start with `snx_`, in any case. The client must not set `X-Soniox-` headers, which the server reserves.
    /// </summary>
    public sealed partial class McpServer
    {
        /// <summary>
        /// The type of the tool, `mcp`.
        /// </summary>
        /// <default>"mcp"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "mcp";

        /// <summary>
        /// Label of the MCP server, unique among the MCP servers of the interaction: up to 32 letters, digits, `_` and `-`. The names of its tools start with the label: `{server_label}_{tool}`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("server_label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServerLabel { get; set; }

        /// <summary>
        /// Public HTTPS URL of the MCP server, on port 443. The MCP server must support the Streamable HTTP transport. Masked when the interaction is retrieved with the REST API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Headers sent with each request, such as `Authorization`. Only `Authorization` and `X-*` headers, up to 32. The values are masked when the interaction is retrieved with the REST API.<br/>
        /// Default Value: {}
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// Tools of the MCP server that Omnio can use. If not set, Omnio can use all the tools that the MCP server lists.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_tools")]
        public global::System.Collections.Generic.IList<string>? AllowedTools { get; set; }

        /// <summary>
        /// Time to wait for each request, including the request that lists the tools, in seconds.<br/>
        /// Default Value: 10
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// When `true`, the `X-Soniox-Interaction-Id` and `X-Soniox-Client-Reference-Id` headers are added to each request.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("send_session_headers")]
        public bool? SendSessionHeaders { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="McpServer" /> class.
        /// </summary>
        /// <param name="serverLabel">
        /// Label of the MCP server, unique among the MCP servers of the interaction: up to 32 letters, digits, `_` and `-`. The names of its tools start with the label: `{server_label}_{tool}`.
        /// </param>
        /// <param name="url">
        /// Public HTTPS URL of the MCP server, on port 443. The MCP server must support the Streamable HTTP transport. Masked when the interaction is retrieved with the REST API.
        /// </param>
        /// <param name="headers">
        /// Headers sent with each request, such as `Authorization`. Only `Authorization` and `X-*` headers, up to 32. The values are masked when the interaction is retrieved with the REST API.<br/>
        /// Default Value: {}
        /// </param>
        /// <param name="allowedTools">
        /// Tools of the MCP server that Omnio can use. If not set, Omnio can use all the tools that the MCP server lists.
        /// </param>
        /// <param name="timeoutSeconds">
        /// Time to wait for each request, including the request that lists the tools, in seconds.<br/>
        /// Default Value: 10
        /// </param>
        /// <param name="sendSessionHeaders">
        /// When `true`, the `X-Soniox-Interaction-Id` and `X-Soniox-Client-Reference-Id` headers are added to each request.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="type">
        /// The type of the tool, `mcp`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public McpServer(
            string serverLabel,
            string url,
            global::System.Collections.Generic.Dictionary<string, string>? headers,
            global::System.Collections.Generic.IList<string>? allowedTools,
            int? timeoutSeconds,
            bool? sendSessionHeaders,
            string type = "mcp")
        {
            this.Type = type;
            this.ServerLabel = serverLabel ?? throw new global::System.ArgumentNullException(nameof(serverLabel));
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Headers = headers;
            this.AllowedTools = allowedTools;
            this.TimeoutSeconds = timeoutSeconds;
            this.SendSessionHeaders = sendSessionHeaders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="McpServer" /> class.
        /// </summary>
        public McpServer()
        {
        }

    }
}