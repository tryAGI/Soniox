
#nullable enable

namespace Soniox
{
    /// <summary>
    /// Transport that carries the audio of the interaction. With `websocket`, the client sends and receives the audio over `ws_url`. With `webrtc`, the client connects a WebRTC peer connection with `webrtc_url` and `ice_servers`, and the audio formats are fixed: `pcm_s16le` at 16000 Hz, mono, for the input, and at 48000 Hz for the output. See [WebRTC](https://docs.soniox.com/omnio/webrtc).<br/>
    /// Default Value: websocket
    /// </summary>
    public enum CreateInteractionPayloadTransport
    {
        /// <summary>
        /// `pcm_s16le` at 16000 Hz, mono, for the input, and at 48000 Hz for the output. See [WebRTC](https://docs.soniox.com/omnio/webrtc).
        /// </summary>
        Webrtc,
        /// <summary>
        /// `pcm_s16le` at 16000 Hz, mono, for the input, and at 48000 Hz for the output. See [WebRTC](https://docs.soniox.com/omnio/webrtc).
        /// </summary>
        Websocket,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateInteractionPayloadTransportExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateInteractionPayloadTransport value)
        {
            return value switch
            {
                CreateInteractionPayloadTransport.Webrtc => "webrtc",
                CreateInteractionPayloadTransport.Websocket => "websocket",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateInteractionPayloadTransport? ToEnum(string value)
        {
            return value switch
            {
                "webrtc" => CreateInteractionPayloadTransport.Webrtc,
                "websocket" => CreateInteractionPayloadTransport.Websocket,
                _ => null,
            };
        }
    }
}