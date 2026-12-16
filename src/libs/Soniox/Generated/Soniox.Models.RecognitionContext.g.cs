
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The domain, names and terms that help Omnio recognize the speech of the user correctly. The size of the context, which the server counts as the number of its characters plus the number of its entries, must not exceed the [maximum size of recognition context](https://docs.soniox.com/omnio/limits-and-quotas#max-recognition-context-size) of the model.
    /// </summary>
    public sealed partial class RecognitionContext
    {
        /// <summary>
        /// Facts about the conversation as key-value pairs, for example the domain or the name of the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("general")]
        public global::System.Collections.Generic.IList<global::Soniox.RecognitionContextItem>? General { get; set; }

        /// <summary>
        /// Background information about the conversation, as free text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Words and names that the user may say, for example product names or jargon.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("terms")]
        public global::System.Collections.Generic.IList<string>? Terms { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RecognitionContext" /> class.
        /// </summary>
        /// <param name="general">
        /// Facts about the conversation as key-value pairs, for example the domain or the name of the user.
        /// </param>
        /// <param name="text">
        /// Background information about the conversation, as free text.
        /// </param>
        /// <param name="terms">
        /// Words and names that the user may say, for example product names or jargon.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RecognitionContext(
            global::System.Collections.Generic.IList<global::Soniox.RecognitionContextItem>? general,
            string? text,
            global::System.Collections.Generic.IList<string>? terms)
        {
            this.General = general;
            this.Text = text;
            this.Terms = terms;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecognitionContext" /> class.
        /// </summary>
        public RecognitionContext()
        {
        }

    }
}