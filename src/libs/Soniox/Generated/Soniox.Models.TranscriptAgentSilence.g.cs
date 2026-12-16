
#nullable enable

namespace Soniox
{
    /// <summary>
    /// A point where Omnio chose to stay silent.
    /// </summary>
    public sealed partial class TranscriptAgentSilence
    {
        /// <summary>
        /// Default Value: agent_silence
        /// </summary>
        /// <default>"agent_silence"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent_silence";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptAgentSilence" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: agent_silence
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptAgentSilence(
            string type = "agent_silence")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptAgentSilence" /> class.
        /// </summary>
        public TranscriptAgentSilence()
        {
        }

    }
}