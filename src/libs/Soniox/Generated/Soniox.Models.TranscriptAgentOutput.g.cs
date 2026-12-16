
#nullable enable

namespace Soniox
{
    /// <summary>
    /// Omnio's output.
    /// </summary>
    public sealed partial class TranscriptAgentOutput
    {
        /// <summary>
        /// Default Value: agent_output
        /// </summary>
        /// <default>"agent_output"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent_output";

        /// <summary>
        /// The words that Omnio spoke. If Omnio stopped speaking before the end of the output, the text holds only the part that the user heard.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptAgentOutput" /> class.
        /// </summary>
        /// <param name="text">
        /// The words that Omnio spoke. If Omnio stopped speaking before the end of the output, the text holds only the part that the user heard.
        /// </param>
        /// <param name="type">
        /// Default Value: agent_output
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptAgentOutput(
            string text,
            string type = "agent_output")
        {
            this.Type = type;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptAgentOutput" /> class.
        /// </summary>
        public TranscriptAgentOutput()
        {
        }

        /// <summary>
        /// Creates a new <see cref="TranscriptAgentOutput"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static TranscriptAgentOutput FromText(string text)
        {
            return new TranscriptAgentOutput
            {
                Text = text,
            };
        }

    }
}