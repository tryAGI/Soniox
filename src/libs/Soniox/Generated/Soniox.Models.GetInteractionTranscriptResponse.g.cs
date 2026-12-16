
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetInteractionTranscriptResponse
    {
        /// <summary>
        /// The transcript items of this page, in the order that `sort` specifies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Soniox.TranscriptItem> Transcript { get; set; }

        /// <summary>
        /// The cursor of the next page, which the client can pass as `cursor`. The server always includes the field, and sets it to `null` on the last page, when there are no more items.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page_cursor")]
        public string? NextPageCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetInteractionTranscriptResponse" /> class.
        /// </summary>
        /// <param name="transcript">
        /// The transcript items of this page, in the order that `sort` specifies.
        /// </param>
        /// <param name="nextPageCursor">
        /// The cursor of the next page, which the client can pass as `cursor`. The server always includes the field, and sets it to `null` on the last page, when there are no more items.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetInteractionTranscriptResponse(
            global::System.Collections.Generic.IList<global::Soniox.TranscriptItem> transcript,
            string? nextPageCursor)
        {
            this.Transcript = transcript ?? throw new global::System.ArgumentNullException(nameof(transcript));
            this.NextPageCursor = nextPageCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetInteractionTranscriptResponse" /> class.
        /// </summary>
        public GetInteractionTranscriptResponse()
        {
        }

    }
}