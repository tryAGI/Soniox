#nullable enable

namespace Soniox
{
    public partial interface IInteractionsClient
    {
        /// <summary>
        /// Get interaction transcript<br/>
        /// Clients can use this endpoint to retrieve the conversation of the interaction as transcript items, oldest first. The client can set `sort=sequence_desc` to start from the most recent item. The server returns the transcript in pages: the client can pass `next_page_cursor` back as `cursor` until `next_page_cursor` is `null`. The transcript leaves out Omnio's outputs of which the user heard nothing.<br/>
        /// The server returns the transcript only after the interaction has ended. During the interaction, the client receives the conversation as it happens, over the connection of the interaction.<br/>
        /// The transcript of a resumed interaction holds only the items that the interaction added. To show a whole conversation across resumed interactions, the client can follow `resumed_from` back, and read the transcript of each interaction.
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="limit">
        /// The maximum number of transcript items that the server returns in one page. The server ignores `limit` when the client sets `cursor`, and uses the limit of the request that returned the first page.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="sort">
        /// The order of the items. With `sequence_asc`, the server returns the oldest items first, and with `sequence_desc`, the most recent items first. The server ignores `sort` when the client sets `cursor`, and keeps the order of the request that returned the first page.<br/>
        /// Default Value: sequence_asc
        /// </param>
        /// <param name="cursor">
        /// The `next_page_cursor` of the previous page. If the client leaves out `cursor`, the server returns the first page.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.GetInteractionTranscriptResponse> GetInteractionTranscriptAsync(
            global::System.Guid interactionId,
            int? limit = default,
            global::Soniox.GetInteractionTranscriptSort? sort = default,
            string? cursor = default,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get interaction transcript<br/>
        /// Clients can use this endpoint to retrieve the conversation of the interaction as transcript items, oldest first. The client can set `sort=sequence_desc` to start from the most recent item. The server returns the transcript in pages: the client can pass `next_page_cursor` back as `cursor` until `next_page_cursor` is `null`. The transcript leaves out Omnio's outputs of which the user heard nothing.<br/>
        /// The server returns the transcript only after the interaction has ended. During the interaction, the client receives the conversation as it happens, over the connection of the interaction.<br/>
        /// The transcript of a resumed interaction holds only the items that the interaction added. To show a whole conversation across resumed interactions, the client can follow `resumed_from` back, and read the transcript of each interaction.
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="limit">
        /// The maximum number of transcript items that the server returns in one page. The server ignores `limit` when the client sets `cursor`, and uses the limit of the request that returned the first page.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="sort">
        /// The order of the items. With `sequence_asc`, the server returns the oldest items first, and with `sequence_desc`, the most recent items first. The server ignores `sort` when the client sets `cursor`, and keeps the order of the request that returned the first page.<br/>
        /// Default Value: sequence_asc
        /// </param>
        /// <param name="cursor">
        /// The `next_page_cursor` of the previous page. If the client leaves out `cursor`, the server returns the first page.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.AutoSDKHttpResponse<global::Soniox.GetInteractionTranscriptResponse>> GetInteractionTranscriptAsResponseAsync(
            global::System.Guid interactionId,
            int? limit = default,
            global::Soniox.GetInteractionTranscriptSort? sort = default,
            string? cursor = default,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}