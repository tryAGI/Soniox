
#nullable enable

namespace Soniox
{
    /// <summary>
    /// One fact about the conversation, as a key and a value.
    /// </summary>
    public sealed partial class RecognitionContextItem
    {
        /// <summary>
        /// The key of the fact, for example `domain`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// The value of the fact, for example `dentistry`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RecognitionContextItem" /> class.
        /// </summary>
        /// <param name="key">
        /// The key of the fact, for example `domain`.
        /// </param>
        /// <param name="value">
        /// The value of the fact, for example `dentistry`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RecognitionContextItem(
            string key,
            string value)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecognitionContextItem" /> class.
        /// </summary>
        public RecognitionContextItem()
        {
        }

    }
}