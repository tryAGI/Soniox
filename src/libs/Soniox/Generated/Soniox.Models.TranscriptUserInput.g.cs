
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The input of the user, spoken or typed.
    /// </summary>
    public sealed partial class TranscriptUserInput
    {
        /// <summary>
        /// Default Value: user_input
        /// </summary>
        /// <default>"user_input"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user_input";

        /// <summary>
        /// The words that the user said or typed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// `true` if the user typed the input instead of speaking it, including an input in which the user both spoke and typed.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("typed")]
        public bool? Typed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptUserInput" /> class.
        /// </summary>
        /// <param name="text">
        /// The words that the user said or typed.
        /// </param>
        /// <param name="typed">
        /// `true` if the user typed the input instead of speaking it, including an input in which the user both spoke and typed.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="type">
        /// Default Value: user_input
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptUserInput(
            string text,
            bool? typed,
            string type = "user_input")
        {
            this.Type = type;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Typed = typed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptUserInput" /> class.
        /// </summary>
        public TranscriptUserInput()
        {
        }

        /// <summary>
        /// Creates a new <see cref="TranscriptUserInput"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static TranscriptUserInput FromText(string text)
        {
            return new TranscriptUserInput
            {
                Text = text,
            };
        }

    }
}