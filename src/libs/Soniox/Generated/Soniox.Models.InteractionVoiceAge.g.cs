
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public enum InteractionVoiceAge
    {
        /// <summary>
        ///
        /// </summary>
        MiddleAged,
        /// <summary>
        ///
        /// </summary>
        Old,
        /// <summary>
        ///
        /// </summary>
        Young,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class InteractionVoiceAgeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InteractionVoiceAge value)
        {
            return value switch
            {
                InteractionVoiceAge.MiddleAged => "middle_aged",
                InteractionVoiceAge.Old => "old",
                InteractionVoiceAge.Young => "young",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InteractionVoiceAge? ToEnum(string value)
        {
            return value switch
            {
                "middle_aged" => InteractionVoiceAge.MiddleAged,
                "old" => InteractionVoiceAge.Old,
                "young" => InteractionVoiceAge.Young,
                _ => null,
            };
        }
    }
}