
#nullable enable

namespace Soniox
{
    /// <summary>
    /// Headers sent with each request, such as `Authorization`. Only `Authorization` and `X-*` headers, up to 32. The values are masked when the interaction is retrieved with the REST API.<br/>
    /// Default Value: {}
    /// </summary>
    public sealed partial class WebhookToolHeaders
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}