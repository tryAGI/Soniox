
#nullable enable

namespace Soniox
{
    /// <summary>
    /// An `event` message that the client sent, which reports an action of the user other than speech (`user`), or an event that happened elsewhere (`system`).
    /// </summary>
    public sealed partial class TranscriptEvent
    {
        /// <summary>
        /// Default Value: event
        /// </summary>
        /// <default>"event"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "event";

        /// <summary>
        /// The content of the event, as the client sent it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Content { get; set; }

        /// <summary>
        /// `user` if the user caused the event, or `system` if the event happened elsewhere.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.TranscriptEventSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Soniox.TranscriptEventSource Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptEvent" /> class.
        /// </summary>
        /// <param name="content">
        /// The content of the event, as the client sent it.
        /// </param>
        /// <param name="source">
        /// `user` if the user caused the event, or `system` if the event happened elsewhere.
        /// </param>
        /// <param name="type">
        /// Default Value: event
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranscriptEvent(
            string content,
            global::Soniox.TranscriptEventSource source,
            string type = "event")
        {
            this.Type = type;
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.Source = source;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranscriptEvent" /> class.
        /// </summary>
        public TranscriptEvent()
        {
        }

    }
}