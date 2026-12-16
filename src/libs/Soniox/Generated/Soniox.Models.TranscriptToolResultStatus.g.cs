
#nullable enable

namespace Soniox
{
    /// <summary>
    /// `ok` if the call succeeded, `error` if the call failed, or `cancelled` if the call ended without a result, for example because the user interrupted Omnio.
    /// </summary>
    public enum TranscriptToolResultStatus
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Ok,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TranscriptToolResultStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TranscriptToolResultStatus value)
        {
            return value switch
            {
                TranscriptToolResultStatus.Cancelled => "cancelled",
                TranscriptToolResultStatus.Error => "error",
                TranscriptToolResultStatus.Ok => "ok",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TranscriptToolResultStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => TranscriptToolResultStatus.Cancelled,
                "error" => TranscriptToolResultStatus.Error,
                "ok" => TranscriptToolResultStatus.Ok,
                _ => null,
            };
        }
    }
}