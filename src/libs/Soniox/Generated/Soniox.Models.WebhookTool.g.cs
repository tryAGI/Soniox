
#nullable enable

namespace Soniox
{
    /// <summary>
    /// A tool that the WebSocket server runs. For each call, the WebSocket server sends the arguments as the JSON body of a POST request to `url`. If the endpoint responds with a 2xx status and a JSON body, Omnio reads the body as the result of the tool. If the endpoint responds with an error status or a body that is not JSON, or does not respond within `timeout_seconds`, the WebSocket server ends the call as failed, and informs Omnio of the failure.<br/>
    /// The name of a tool must not start with `snx_`, in any case. `parameters` must be nested at most 64 levels deep, and must not contain NaN or Infinity. The client must not set `X-Soniox-` headers, which the server reserves.
    /// </summary>
    public sealed partial class WebhookTool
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
        /// The type of the tool, `webhook`.
        /// </summary>
        /// <default>"webhook"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "webhook";

        /// <summary>
        /// Public HTTPS URL of the endpoint, on port 443. Soniox sends a POST request with the arguments as the JSON body. Masked when the interaction is retrieved with the REST API.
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
        /// Time to wait for the response, in seconds.<br/>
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
        /// Initializes a new instance of the <see cref="WebhookTool" /> class.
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
        /// <param name="url">
        /// Public HTTPS URL of the endpoint, on port 443. Soniox sends a POST request with the arguments as the JSON body. Masked when the interaction is retrieved with the REST API.
        /// </param>
        /// <param name="headers">
        /// Headers sent with each request, such as `Authorization`. Only `Authorization` and `X-*` headers, up to 32. The values are masked when the interaction is retrieved with the REST API.<br/>
        /// Default Value: {}
        /// </param>
        /// <param name="timeoutSeconds">
        /// Time to wait for the response, in seconds.<br/>
        /// Default Value: 10
        /// </param>
        /// <param name="sendSessionHeaders">
        /// When `true`, the `X-Soniox-Interaction-Id` and `X-Soniox-Client-Reference-Id` headers are added to each request.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="type">
        /// The type of the tool, `webhook`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WebhookTool(
            string name,
            string description,
            object parameters,
            string url,
            global::System.Collections.Generic.Dictionary<string, string>? headers,
            int? timeoutSeconds,
            bool? sendSessionHeaders,
            string type = "webhook")
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Parameters = parameters ?? throw new global::System.ArgumentNullException(nameof(parameters));
            this.Type = type;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Headers = headers;
            this.TimeoutSeconds = timeoutSeconds;
            this.SendSessionHeaders = sendSessionHeaders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookTool" /> class.
        /// </summary>
        public WebhookTool()
        {
        }

    }
}