
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public enum InteractionVoiceGender
    {
        /// <summary>
        ///
        /// </summary>
        Female,
        /// <summary>
        ///
        /// </summary>
        Male,
        /// <summary>
        ///
        /// </summary>
        Neutral,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class InteractionVoiceGenderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InteractionVoiceGender value)
        {
            return value switch
            {
                InteractionVoiceGender.Female => "female",
                InteractionVoiceGender.Male => "male",
                InteractionVoiceGender.Neutral => "neutral",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InteractionVoiceGender? ToEnum(string value)
        {
            return value switch
            {
                "female" => InteractionVoiceGender.Female,
                "male" => InteractionVoiceGender.Male,
                "neutral" => InteractionVoiceGender.Neutral,
                _ => null,
            };
        }
    }
}