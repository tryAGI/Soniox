#nullable enable

namespace Soniox
{
    public partial interface IInteractionsClient
    {
        /// <summary>
        /// Resume interaction<br/>
        /// Clients can use this endpoint to create a new interaction that continues an ended interaction. Omnio picks up the conversation so far, including the earlier interactions in the chain of resumed interactions. The conversation of an interaction that the client deleted with `detach_continuations` is no longer part of the chain.<br/>
        /// The new interaction keeps the model, instructions, voice, tools, languages and audio formats of the interaction it resumes. The request body can set only the parameters of the new connection. If the client leaves out a field, the new interaction keeps the value of the interaction it resumes.<br/>
        /// The client can resume only an interaction that has ended, and that a client connected to. The server returns the new interaction with a temporary API key, as for [Create interaction](https://docs.soniox.com/api-reference/interactions/create_interaction).
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.CreateInteractionResponse> ResumeInteractionAsync(
            global::System.Guid interactionId,

            global::Soniox.ResumeInteractionPayload request,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Resume interaction<br/>
        /// Clients can use this endpoint to create a new interaction that continues an ended interaction. Omnio picks up the conversation so far, including the earlier interactions in the chain of resumed interactions. The conversation of an interaction that the client deleted with `detach_continuations` is no longer part of the chain.<br/>
        /// The new interaction keeps the model, instructions, voice, tools, languages and audio formats of the interaction it resumes. The request body can set only the parameters of the new connection. If the client leaves out a field, the new interaction keeps the value of the interaction it resumes.<br/>
        /// The client can resume only an interaction that has ended, and that a client connected to. The server returns the new interaction with a temporary API key, as for [Create interaction](https://docs.soniox.com/api-reference/interactions/create_interaction).
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.AutoSDKHttpResponse<global::Soniox.CreateInteractionResponse>> ResumeInteractionAsResponseAsync(
            global::System.Guid interactionId,

            global::Soniox.ResumeInteractionPayload request,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Resume interaction<br/>
        /// Clients can use this endpoint to create a new interaction that continues an ended interaction. Omnio picks up the conversation so far, including the earlier interactions in the chain of resumed interactions. The conversation of an interaction that the client deleted with `detach_continuations` is no longer part of the chain.<br/>
        /// The new interaction keeps the model, instructions, voice, tools, languages and audio formats of the interaction it resumes. The request body can set only the parameters of the new connection. If the client leaves out a field, the new interaction keeps the value of the interaction it resumes.<br/>
        /// The client can resume only an interaction that has ended, and that a client connected to. The server returns the new interaction with a temporary API key, as for [Create interaction](https://docs.soniox.com/api-reference/interactions/create_interaction).
        /// </summary>
        /// <param name="interactionId"></param>
        /// <param name="maxDurationMs">
        /// The longest time that the interaction can stay connected, in milliseconds, from 1,000 to 7,200,000 (two hours). When the time runs out, the WebSocket server ends the interaction with the end reason `max_duration`. The new interaction does not inherit this value from the interaction it resumes.<br/>
        /// Default Value: 3600000
        /// </param>
        /// <param name="opening">
        /// The party that speaks first when the new interaction starts. If the client sets `mode` to `agent` without `text`, Omnio picks the conversation back up. If the client leaves the field out, or sets it to `null`, the new interaction keeps the opening of the interaction it resumes. See [Opening](https://docs.soniox.com/omnio/opening).
        /// </param>
        /// <param name="timezone">
        /// The IANA time zone of the user, for example `Europe/Ljubljana`. Omnio knows the current date and the local time in this time zone. The server rejects an unknown time zone with the error type `invalid_request`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the time zone of the interaction it resumes.
        /// </param>
        /// <param name="speed">
        /// How fast Omnio speaks in the new interaction, from 0.7 to 1.3, where 1 is the normal speed of the voice. The client cannot change the speed during the interaction. If the client leaves the field out, or sets it to `null`, the new interaction keeps the speed of the interaction it resumes. The server rejects a speed outside the range with the error type `invalid_request`. See [Speed](https://docs.soniox.com/omnio/voices#speed).
        /// </param>
        /// <param name="typingEnabled">
        /// If `true`, the WebSocket server accepts `user_text` messages with the text that the user types, and Omnio knows that the user can type. If `false`, the WebSocket server rejects each `user_text` message with `user_text_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </param>
        /// <param name="userEventsEnabled">
        /// If `true`, the WebSocket server accepts `event` messages with the `source` `user`, which report actions of the user other than speech. If `false`, the WebSocket server rejects these events with `event_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </param>
        /// <param name="systemEventsEnabled">
        /// If `true`, the WebSocket server accepts `event` messages with the `source` `system`, which report events that happen outside the conversation. If `false`, the WebSocket server rejects these events with `event_rejected`. If the client leaves the field out, or sets it to `null`, the new interaction keeps the value of the interaction it resumes.
        /// </param>
        /// <param name="clientReferenceId">
        /// An identifier that the client chooses for the interaction, such as the ID of a user, a ticket or a call. The identifier must not exceed the [maximum length of client reference ID](https://docs.soniox.com/omnio/limits-and-quotas#max-client-reference-id-length). If the identifier is longer, the server rejects the configuration with the error type `invalid_request`. The new interaction does not inherit this value from the interaction it resumes.
        /// </param>
        /// <param name="initialState">
        /// The state of the application as the new interaction starts, as in [Create interaction](https://docs.soniox.com/api-reference/interactions/create_interaction). The new interaction does not inherit the state of the interaction it resumes, which describes the application at an earlier time. The client can set a name to `null` to inform Omnio that a part of the application that the earlier interaction showed no longer exists. See [State](https://docs.soniox.com/omnio/state#resumed-interactions).
        /// </param>
        /// <param name="connectTimeoutMs">
        /// Time that a client has to connect to the interaction, in milliseconds. The temporary API key expires at the same time, returned as `expires_at`.<br/>
        /// Default Value: 60000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Soniox.CreateInteractionResponse> ResumeInteractionAsync(
            global::System.Guid interactionId,
            int? maxDurationMs = default,
            global::Soniox.InteractionOpening? opening = default,
            string? timezone = default,
            double? speed = default,
            bool? typingEnabled = default,
            bool? userEventsEnabled = default,
            bool? systemEventsEnabled = default,
            string? clientReferenceId = default,
            object? initialState = default,
            int? connectTimeoutMs = default,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}