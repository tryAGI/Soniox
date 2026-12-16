
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The user talked over Omnio's output at this point, after part of the output had played.
    /// </summary>
    public sealed partial class TranscriptInterruption
    {
        /// <summary>
        /// Default Value: interruption
        /// </summary>
        /// <default>"interruption"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "interruption";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptInterruption" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: interruption
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptInterruption(
            string type = "interruption")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptInterruption" /> class.
        /// </summary>
        public TranscriptInterruption()
        {
        }

    }
}