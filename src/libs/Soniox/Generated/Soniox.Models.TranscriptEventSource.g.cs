
#nullable enable

namespace Soniox
{
    /// <summary>
    /// `user` if the user caused the event, or `system` if the event happened elsewhere.
    /// </summary>
    public enum TranscriptEventSource
    {
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TranscriptEventSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TranscriptEventSource value)
        {
            return value switch
            {
                TranscriptEventSource.System => "system",
                TranscriptEventSource.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TranscriptEventSource? ToEnum(string value)
        {
            return value switch
            {
                "system" => TranscriptEventSource.System,
                "user" => TranscriptEventSource.User,
                _ => null,
            };
        }
    }
}