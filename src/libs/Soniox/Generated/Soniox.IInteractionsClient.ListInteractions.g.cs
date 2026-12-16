#nullable enable

namespace Soniox
{
    public partial interface IInteractionsClient
    {
        /// <summary>
        /// List interactions<br/>
        /// Clients can use this endpoint to list the interactions of the project, newest first. The server returns the interactions in pages. The items of the list do not include the configuration of each interaction. The client can get a single interaction to read its configuration.
        /// </summary>
        /// <param name="limit">
        /// The maximum number of interactions that the server returns in one page. The server ignores `limit` when the client sets `cursor`, and uses the limit of the request that returned the first page.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="cursor">
        /// The `next_page_cursor` of the previous page. If the client leaves out `cursor`, the server returns the first page.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.ListInteractionsResponse> ListInteractionsAsync(
            int? limit = default,
            string? cursor = default,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List interactions<br/>
        /// Clients can use this endpoint to list the interactions of the project, newest first. The server returns the interactions in pages. The items of the list do not include the configuration of each interaction. The client can get a single interaction to read its configuration.
        /// </summary>
        /// <param name="limit">
        /// The maximum number of interactions that the server returns in one page. The server ignores `limit` when the client sets `cursor`, and uses the limit of the request that returned the first page.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="cursor">
        /// The `next_page_cursor` of the previous page. If the client leaves out `cursor`, the server returns the first page.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.AutoSDKHttpResponse<global::Soniox.ListInteractionsResponse>> ListInteractionsAsResponseAsync(
            int? limit = default,
            string? cursor = default,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}