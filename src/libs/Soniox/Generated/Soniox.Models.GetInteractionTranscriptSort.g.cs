
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The order of the items. With `sequence_asc`, the server returns the oldest items first, and with `sequence_desc`, the most recent items first. The server ignores `sort` when the client sets `cursor`, and keeps the order of the request that returned the first page.<br/>
    /// Default Value: sequence_asc
    /// </summary>
    public enum GetInteractionTranscriptSort
    {
        /// <summary>
        ///
        /// </summary>
        SequenceAsc,
        /// <summary>
        ///
        /// </summary>
        SequenceDesc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetInteractionTranscriptSortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetInteractionTranscriptSort value)
        {
            return value switch
            {
                GetInteractionTranscriptSort.SequenceAsc => "sequence_asc",
                GetInteractionTranscriptSort.SequenceDesc => "sequence_desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetInteractionTranscriptSort? ToEnum(string value)
        {
            return value switch
            {
                "sequence_asc" => GetInteractionTranscriptSort.SequenceAsc,
                "sequence_desc" => GetInteractionTranscriptSort.SequenceDesc,
                _ => null,
            };
        }
    }
}