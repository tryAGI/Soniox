
#nullable enable

namespace Soniox
{
    /// <summary>
    /// Format of the audio that the client sends. With `auto`, the container format is detected from the stream (aac, aiff, amr, asf, flac, mp3, ogg, wav, webm). The other values are raw encodings.<br/>
    /// Default Value: pcm_s16le
    /// </summary>
    public enum CreateInteractionPayloadInputAudioFormat
    {
        /// <summary>
        ///
        /// </summary>
        Alaw,
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Mulaw,
        /// <summary>
        ///
        /// </summary>
        PcmF32be,
        /// <summary>
        ///
        /// </summary>
        PcmF32le,
        /// <summary>
        ///
        /// </summary>
        PcmF64be,
        /// <summary>
        ///
        /// </summary>
        PcmF64le,
        /// <summary>
        ///
        /// </summary>
        PcmS16be,
        /// <summary>
        ///
        /// </summary>
        PcmS16le,
        /// <summary>
        ///
        /// </summary>
        PcmS24be,
        /// <summary>
        ///
        /// </summary>
        PcmS24le,
        /// <summary>
        ///
        /// </summary>
        PcmS32be,
        /// <summary>
        ///
        /// </summary>
        PcmS32le,
        /// <summary>
        ///
        /// </summary>
        PcmS8,
        /// <summary>
        ///
        /// </summary>
        PcmU16be,
        /// <summary>
        ///
        /// </summary>
        PcmU16le,
        /// <summary>
        ///
        /// </summary>
        PcmU24be,
        /// <summary>
        ///
        /// </summary>
        PcmU24le,
        /// <summary>
        ///
        /// </summary>
        PcmU32be,
        /// <summary>
        ///
        /// </summary>
        PcmU32le,
        /// <summary>
        ///
        /// </summary>
        PcmU8,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateInteractionPayloadInputAudioFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateInteractionPayloadInputAudioFormat value)
        {
            return value switch
            {
                CreateInteractionPayloadInputAudioFormat.Alaw => "alaw",
                CreateInteractionPayloadInputAudioFormat.Auto => "auto",
                CreateInteractionPayloadInputAudioFormat.Mulaw => "mulaw",
                CreateInteractionPayloadInputAudioFormat.PcmF32be => "pcm_f32be",
                CreateInteractionPayloadInputAudioFormat.PcmF32le => "pcm_f32le",
                CreateInteractionPayloadInputAudioFormat.PcmF64be => "pcm_f64be",
                CreateInteractionPayloadInputAudioFormat.PcmF64le => "pcm_f64le",
                CreateInteractionPayloadInputAudioFormat.PcmS16be => "pcm_s16be",
                CreateInteractionPayloadInputAudioFormat.PcmS16le => "pcm_s16le",
                CreateInteractionPayloadInputAudioFormat.PcmS24be => "pcm_s24be",
                CreateInteractionPayloadInputAudioFormat.PcmS24le => "pcm_s24le",
                CreateInteractionPayloadInputAudioFormat.PcmS32be => "pcm_s32be",
                CreateInteractionPayloadInputAudioFormat.PcmS32le => "pcm_s32le",
                CreateInteractionPayloadInputAudioFormat.PcmS8 => "pcm_s8",
                CreateInteractionPayloadInputAudioFormat.PcmU16be => "pcm_u16be",
                CreateInteractionPayloadInputAudioFormat.PcmU16le => "pcm_u16le",
                CreateInteractionPayloadInputAudioFormat.PcmU24be => "pcm_u24be",
                CreateInteractionPayloadInputAudioFormat.PcmU24le => "pcm_u24le",
                CreateInteractionPayloadInputAudioFormat.PcmU32be => "pcm_u32be",
                CreateInteractionPayloadInputAudioFormat.PcmU32le => "pcm_u32le",
                CreateInteractionPayloadInputAudioFormat.PcmU8 => "pcm_u8",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateInteractionPayloadInputAudioFormat? ToEnum(string value)
        {
            return value switch
            {
                "alaw" => CreateInteractionPayloadInputAudioFormat.Alaw,
                "auto" => CreateInteractionPayloadInputAudioFormat.Auto,
                "mulaw" => CreateInteractionPayloadInputAudioFormat.Mulaw,
                "pcm_f32be" => CreateInteractionPayloadInputAudioFormat.PcmF32be,
                "pcm_f32le" => CreateInteractionPayloadInputAudioFormat.PcmF32le,
                "pcm_f64be" => CreateInteractionPayloadInputAudioFormat.PcmF64be,
                "pcm_f64le" => CreateInteractionPayloadInputAudioFormat.PcmF64le,
                "pcm_s16be" => CreateInteractionPayloadInputAudioFormat.PcmS16be,
                "pcm_s16le" => CreateInteractionPayloadInputAudioFormat.PcmS16le,
                "pcm_s24be" => CreateInteractionPayloadInputAudioFormat.PcmS24be,
                "pcm_s24le" => CreateInteractionPayloadInputAudioFormat.PcmS24le,
                "pcm_s32be" => CreateInteractionPayloadInputAudioFormat.PcmS32be,
                "pcm_s32le" => CreateInteractionPayloadInputAudioFormat.PcmS32le,
                "pcm_s8" => CreateInteractionPayloadInputAudioFormat.PcmS8,
                "pcm_u16be" => CreateInteractionPayloadInputAudioFormat.PcmU16be,
                "pcm_u16le" => CreateInteractionPayloadInputAudioFormat.PcmU16le,
                "pcm_u24be" => CreateInteractionPayloadInputAudioFormat.PcmU24be,
                "pcm_u24le" => CreateInteractionPayloadInputAudioFormat.PcmU24le,
                "pcm_u32be" => CreateInteractionPayloadInputAudioFormat.PcmU32be,
                "pcm_u32le" => CreateInteractionPayloadInputAudioFormat.PcmU32le,
                "pcm_u8" => CreateInteractionPayloadInputAudioFormat.PcmU8,
                _ => null,
            };
        }
    }
}