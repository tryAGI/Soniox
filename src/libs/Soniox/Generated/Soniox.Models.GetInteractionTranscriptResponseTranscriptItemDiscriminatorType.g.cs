
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public enum GetInteractionTranscriptResponseTranscriptItemDiscriminatorType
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
    public static class GetInteractionTranscriptResponseTranscriptItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetInteractionTranscriptResponseTranscriptItemDiscriminatorType value)
        {
            return value switch
            {
                GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.AgentOutput => "agent_output",
                GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.AgentSilence => "agent_silence",
                GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.Event => "event",
                GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.Interruption => "interruption",
                GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.ToolCall => "tool_call",
                GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.ToolResult => "tool_result",
                GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.UserInput => "user_input",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetInteractionTranscriptResponseTranscriptItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent_output" => GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.AgentOutput,
                "agent_silence" => GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.AgentSilence,
                "event" => GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.Event,
                "interruption" => GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.Interruption,
                "tool_call" => GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.ToolCall,
                "tool_result" => GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.ToolResult,
                "user_input" => GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.UserInput,
                _ => null,
            };
        }
    }
}