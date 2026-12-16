
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListInteractionsResponse
    {
        /// <summary>
        /// The interactions of this page, newest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interactions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Soniox.InteractionSummary> Interactions { get; set; }

        /// <summary>
        /// The cursor of the next page, which the client can pass as `cursor`. The server always includes the field, and sets it to `null` on the last page, when there are no more interactions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page_cursor")]
        public string? NextPageCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListInteractionsResponse" /> class.
        /// </summary>
        /// <param name="interactions">
        /// The interactions of this page, newest first.
        /// </param>
        /// <param name="nextPageCursor">
        /// The cursor of the next page, which the client can pass as `cursor`. The server always includes the field, and sets it to `null` on the last page, when there are no more interactions.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListInteractionsResponse(
            global::System.Collections.Generic.IList<global::Soniox.InteractionSummary> interactions,
            string? nextPageCursor)
        {
            this.Interactions = interactions ?? throw new global::System.ArgumentNullException(nameof(interactions));
            this.NextPageCursor = nextPageCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListInteractionsResponse" /> class.
        /// </summary>
        public ListInteractionsResponse()
        {
        }

    }
}