
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AgentOutput,
        /// <summary>
        ///
        /// </summary>
        AgentSilence,
        /// <summary>
        ///
        /// </summary>
        Event,
        /// <summary>
        ///
        /// </summary>
        Interruption,
        /// <summary>
        ///
        /// </summary>
        ToolCall,
        /// <summary>
        ///
        /// </summary>
        ToolResult,
        /// <summary>
        ///
        /// </summary>
        UserInput,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateInteractionPayloadHistoryVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.AgentOutput => "agent_output",
                CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.AgentSilence => "agent_silence",
                CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.Event => "event",
                CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.Interruption => "interruption",
                CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.ToolCall => "tool_call",
                CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.ToolResult => "tool_result",
                CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.UserInput => "user_input",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent_output" => CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.AgentOutput,
                "agent_silence" => CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.AgentSilence,
                "event" => CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.Event,
                "interruption" => CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.Interruption,
                "tool_call" => CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.ToolCall,
                "tool_result" => CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.ToolResult,
                "user_input" => CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType.UserInput,
                _ => null,
            };
        }
    }
}