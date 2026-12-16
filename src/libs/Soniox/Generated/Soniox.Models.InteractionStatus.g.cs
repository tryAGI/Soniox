
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The status of the interaction.<br/>
    /// - `in_progress`: The interaction has not ended, including an interaction that is waiting for a client to connect.<br/>
    /// - `completed`: The interaction ended with the end reason `client_stop`, `client_disconnect`, `max_duration` or `context_limit_exceeded`.<br/>
    /// - `error`: The interaction ended with any other end reason, except `never_connected`.<br/>
    /// - `rejected`: No client connected to the interaction before `expires_at`, and the interaction ended with the end reason `never_connected`.
    /// </summary>
    public enum InteractionStatus
    {
        /// <summary>
        /// The interaction ended with the end reason `client_stop`, `client_disconnect`, `max_duration` or `context_limit_exceeded`.
        /// </summary>
        Completed,
        /// <summary>
        /// The interaction ended with any other end reason, except `never_connected`.
        /// </summary>
        Error,
        /// <summary>
        /// The interaction has not ended, including an interaction that is waiting for a client to connect.
        /// </summary>
        InProgress,
        /// <summary>
        /// No client connected to the interaction before `expires_at`, and the interaction ended with the end reason `never_connected`.
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class InteractionStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InteractionStatus value)
        {
            return value switch
            {
                InteractionStatus.Completed => "completed",
                InteractionStatus.Error => "error",
                InteractionStatus.InProgress => "in_progress",
                InteractionStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InteractionStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => InteractionStatus.Completed,
                "error" => InteractionStatus.Error,
                "in_progress" => InteractionStatus.InProgress,
                "rejected" => InteractionStatus.Rejected,
                _ => null,
            };
        }
    }
}