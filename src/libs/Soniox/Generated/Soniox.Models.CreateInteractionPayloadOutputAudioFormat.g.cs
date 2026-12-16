
#nullable enable

namespace Soniox
{
    /// <summary>
    /// Format of the audio of Omnio's output.<br/>
    /// Default Value: pcm_s16le
    /// </summary>
    public enum CreateInteractionPayloadOutputAudioFormat
    {
        /// <summary>
        ///
        /// </summary>
        Aac,
        /// <summary>
        ///
        /// </summary>
        Alaw,
        /// <summary>
        ///
        /// </summary>
        Flac,
        /// <summary>
        ///
        /// </summary>
        Mp3,
        /// <summary>
        ///
        /// </summary>
        Mulaw,
        /// <summary>
        ///
        /// </summary>
        Opus,
        /// <summary>
        ///
        /// </summary>
        PcmF32le,
        /// <summary>
        ///
        /// </summary>
        PcmS16le,
        /// <summary>
        ///
        /// </summary>
        Wav,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateInteractionPayloadOutputAudioFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateInteractionPayloadOutputAudioFormat value)
        {
            return value switch
            {
                CreateInteractionPayloadOutputAudioFormat.Aac => "aac",
                CreateInteractionPayloadOutputAudioFormat.Alaw => "alaw",
                CreateInteractionPayloadOutputAudioFormat.Flac => "flac",
                CreateInteractionPayloadOutputAudioFormat.Mp3 => "mp3",
                CreateInteractionPayloadOutputAudioFormat.Mulaw => "mulaw",
                CreateInteractionPayloadOutputAudioFormat.Opus => "opus",
                CreateInteractionPayloadOutputAudioFormat.PcmF32le => "pcm_f32le",
                CreateInteractionPayloadOutputAudioFormat.PcmS16le => "pcm_s16le",
                CreateInteractionPayloadOutputAudioFormat.Wav => "wav",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateInteractionPayloadOutputAudioFormat? ToEnum(string value)
        {
            return value switch
            {
                "aac" => CreateInteractionPayloadOutputAudioFormat.Aac,
                "alaw" => CreateInteractionPayloadOutputAudioFormat.Alaw,
                "flac" => CreateInteractionPayloadOutputAudioFormat.Flac,
                "mp3" => CreateInteractionPayloadOutputAudioFormat.Mp3,
                "mulaw" => CreateInteractionPayloadOutputAudioFormat.Mulaw,
                "opus" => CreateInteractionPayloadOutputAudioFormat.Opus,
                "pcm_f32le" => CreateInteractionPayloadOutputAudioFormat.PcmF32le,
                "pcm_s16le" => CreateInteractionPayloadOutputAudioFormat.PcmS16le,
                "wav" => CreateInteractionPayloadOutputAudioFormat.Wav,
                _ => null,
            };
        }
    }
}