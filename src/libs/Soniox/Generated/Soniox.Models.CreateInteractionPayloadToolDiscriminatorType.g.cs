
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateInteractionPayloadToolDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Function,
        /// <summary>
        ///
        /// </summary>
        Mcp,
        /// <summary>
        ///
        /// </summary>
        Webhook,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateInteractionPayloadToolDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateInteractionPayloadToolDiscriminatorType value)
        {
            return value switch
            {
                CreateInteractionPayloadToolDiscriminatorType.Function => "function",
                CreateInteractionPayloadToolDiscriminatorType.Mcp => "mcp",
                CreateInteractionPayloadToolDiscriminatorType.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateInteractionPayloadToolDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "function" => CreateInteractionPayloadToolDiscriminatorType.Function,
                "mcp" => CreateInteractionPayloadToolDiscriminatorType.Mcp,
                "webhook" => CreateInteractionPayloadToolDiscriminatorType.Webhook,
                _ => null,
            };
        }
    }
}