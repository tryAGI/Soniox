
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The reason the interaction ended.<br/>
    /// - `client_stop`: The client sent `stop`.<br/>
    /// - `client_disconnect`: The client closed the connection without sending `stop`, the connection dropped, or the client stopped answering pings.<br/>
    /// - `max_duration`: The interaction reached `max_duration_ms`.<br/>
    /// - `context_limit_exceeded`: The conversation grew beyond the size that the model can hold.<br/>
    /// - `client_stalled`: The client stopped reading messages, and the messages that wait to be sent to the client exceeded the [unread message limit](https://docs.soniox.com/omnio/limits-and-quotas#unread-message-limit).<br/>
    /// - `invalid_request`: The client sent a message that the WebSocket server does not accept, such as an audio message larger than the [maximum size of an audio message](https://docs.soniox.com/omnio/limits-and-quotas#max-audio-message-size).<br/>
    /// - `tool_setup_failed`: The WebSocket server could not set up the tools, for example because it could not list the tools of an MCP server.<br/>
    /// - `server_error`: A failure occurred on the Soniox side.<br/>
    /// - `server_shutdown`: The WebSocket server shut down during the interaction. The client can resume the interaction to continue the conversation.<br/>
    /// - `never_connected`: No client connected to the interaction before `expires_at`.<br/>
    /// - `unknown`: The server could not classify the end reason.
    /// </summary>
    public enum InteractionEndReason
    {
        /// <summary>
        /// The client closed the connection without sending `stop`, the connection dropped, or the client stopped answering pings.
        /// </summary>
        ClientDisconnect,
        /// <summary>
        /// The client stopped reading messages, and the messages that wait to be sent to the client exceeded the [unread message limit](https://docs.soniox.com/omnio/limits-and-quotas#unread-message-limit).
        /// </summary>
        ClientStalled,
        /// <summary>
        /// The client sent `stop`.
        /// </summary>
        ClientStop,
        /// <summary>
        /// The conversation grew beyond the size that the model can hold.
        /// </summary>
        ContextLimitExceeded,
        /// <summary>
        /// The client sent a message that the WebSocket server does not accept, such as an audio message larger than the [maximum size of an audio message](https://docs.soniox.com/omnio/limits-and-quotas#max-audio-message-size).
        /// </summary>
        InvalidRequest,
        /// <summary>
        /// The interaction reached `max_duration_ms`.
        /// </summary>
        MaxDuration,
        /// <summary>
        /// No client connected to the interaction before `expires_at`.
        /// </summary>
        NeverConnected,
        /// <summary>
        /// A failure occurred on the Soniox side.
        /// </summary>
        ServerError,
        /// <summary>
        /// The WebSocket server shut down during the interaction. The client can resume the interaction to continue the conversation.
        /// </summary>
        ServerShutdown,
        /// <summary>
        /// The WebSocket server could not set up the tools, for example because it could not list the tools of an MCP server.
        /// </summary>
        ToolSetupFailed,
        /// <summary>
        /// The server could not classify the end reason.
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class InteractionEndReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InteractionEndReason value)
        {
            return value switch
            {
                InteractionEndReason.ClientDisconnect => "client_disconnect",
                InteractionEndReason.ClientStalled => "client_stalled",
                InteractionEndReason.ClientStop => "client_stop",
                InteractionEndReason.ContextLimitExceeded => "context_limit_exceeded",
                InteractionEndReason.InvalidRequest => "invalid_request",
                InteractionEndReason.MaxDuration => "max_duration",
                InteractionEndReason.NeverConnected => "never_connected",
                InteractionEndReason.ServerError => "server_error",
                InteractionEndReason.ServerShutdown => "server_shutdown",
                InteractionEndReason.ToolSetupFailed => "tool_setup_failed",
                InteractionEndReason.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InteractionEndReason? ToEnum(string value)
        {
            return value switch
            {
                "client_disconnect" => InteractionEndReason.ClientDisconnect,
                "client_stalled" => InteractionEndReason.ClientStalled,
                "client_stop" => InteractionEndReason.ClientStop,
                "context_limit_exceeded" => InteractionEndReason.ContextLimitExceeded,
                "invalid_request" => InteractionEndReason.InvalidRequest,
                "max_duration" => InteractionEndReason.MaxDuration,
                "never_connected" => InteractionEndReason.NeverConnected,
                "server_error" => InteractionEndReason.ServerError,
                "server_shutdown" => InteractionEndReason.ServerShutdown,
                "tool_setup_failed" => InteractionEndReason.ToolSetupFailed,
                "unknown" => InteractionEndReason.Unknown,
                _ => null,
            };
        }
    }
}