
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InteractionOpeningVariant2
    {
        /// <summary>
        /// `user` if Omnio waits for the user to speak first, or `agent` if Omnio opens the conversation.
        /// </summary>
        /// <default>"agent"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        public string Mode { get; set; } = "agent";

        /// <summary>
        /// Opening line that Omnio speaks word for word. Only with the `mode` `agent`. If empty, Omnio writes its own opening.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractionOpeningVariant2" /> class.
        /// </summary>
        /// <param name="text">
        /// Opening line that Omnio speaks word for word. Only with the `mode` `agent`. If empty, Omnio writes its own opening.
        /// </param>
        /// <param name="mode">
        /// `user` if Omnio waits for the user to speak first, or `agent` if Omnio opens the conversation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InteractionOpeningVariant2(
            string? text,
            string mode = "agent")
        {
            this.Mode = mode;
            this.Text = text;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractionOpeningVariant2" /> class.
        /// </summary>
        public InteractionOpeningVariant2()
        {
        }

    }
}