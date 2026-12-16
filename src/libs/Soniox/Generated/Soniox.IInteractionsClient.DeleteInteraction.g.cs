#nullable enable

namespace Soniox
{
    public partial interface IInteractionsClient
    {
        /// <summary>
        /// Delete interaction<br/>
        /// Clients can use this endpoint to permanently delete an interaction and its transcript. The client can delete an interaction that has ended, or an interaction that no client has connected to yet. After the server deletes an interaction that no client has connected to, the temporary API key of the interaction no longer admits a connection.<br/>
        /// The history of an interaction that resumed this interaction includes the conversation of this interaction. The server therefore deletes an interaction that other interactions resumed only if the client sets `detach_continuations=true`. The interactions that resumed the deleted interaction keep their own transcripts, but a later resume of them no longer includes the conversation of the deleted interaction.
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="detachContinuations">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteInteractionAsync(
            global::System.Guid interactionId,
            bool? detachContinuations = default,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete interaction<br/>
        /// Clients can use this endpoint to permanently delete an interaction and its transcript. The client can delete an interaction that has ended, or an interaction that no client has connected to yet. After the server deletes an interaction that no client has connected to, the temporary API key of the interaction no longer admits a connection.<br/>
        /// The history of an interaction that resumed this interaction includes the conversation of this interaction. The server therefore deletes an interaction that other interactions resumed only if the client sets `detach_continuations=true`. The interactions that resumed the deleted interaction keep their own transcripts, but a later resume of them no longer includes the conversation of the deleted interaction.
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="detachContinuations">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.AutoSDKHttpResponse> DeleteInteractionAsResponseAsync(
            global::System.Guid interactionId,
            bool? detachContinuations = default,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}