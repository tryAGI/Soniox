#nullable enable

namespace Soniox
{
    public partial interface IInteractionsClient
    {
        /// <summary>
        /// Get interaction<br/>
        /// Clients can use this endpoint to retrieve an interaction: its status, its timing, its end reason, and the configuration that it runs with. The server masks the URLs and the header values of `webhook` tools and `mcp` servers in the configuration.
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.InteractionResponse> GetInteractionAsync(
            global::System.Guid interactionId,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get interaction<br/>
        /// Clients can use this endpoint to retrieve an interaction: its status, its timing, its end reason, and the configuration that it runs with. The server masks the URLs and the header values of `webhook` tools and `mcp` servers in the configuration.
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.AutoSDKHttpResponse<global::Soniox.InteractionResponse>> GetInteractionAsResponseAsync(
            global::System.Guid interactionId,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}