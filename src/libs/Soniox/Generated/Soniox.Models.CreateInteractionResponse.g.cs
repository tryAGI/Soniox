
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateInteractionResponse
    {
        /// <summary>
        /// The ID of the interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interaction_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid InteractionId { get; set; }

        /// <summary>
        /// The interaction model that the interaction runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// The WebSocket URL that the client must open. The URL already contains the `interaction_id` of the interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ws_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WsUrl { get; set; }

        /// <summary>
        /// The single-use temporary API key of the interaction. The client must pass the key when it opens `ws_url`, in the `Authorization` header or as a WebSocket subprotocol, and must not put the key in the URL. The key admits one connection, before `expires_at`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("temp_api_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TempApiKey { get; set; }

        /// <summary>
        /// The longest time that the interaction can stay connected, in milliseconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxDurationMs { get; set; }

        /// <summary>
        /// The time by which a client must connect. After this time, the temporary API key no longer admits a connection, and the server ends the interaction with the status `rejected` and the end reason `never_connected`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ExpiresAt { get; set; }

        /// <summary>
        /// The ID of the interaction that this interaction continues, if the client created this interaction by resuming another one. Otherwise `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resumed_from")]
        public global::System.Guid? ResumedFrom { get; set; }

        /// <summary>
        /// The URL to which the client must send the SDP offer of its WebRTC peer connection, if the interaction uses the `webrtc` transport. Otherwise `null`. The client must send the offer with `POST`, and must authenticate the request with `temp_api_key` as a bearer token. The interaction also accepts a connection on `ws_url`, for a client whose WebRTC connection fails. See [WebRTC](https://docs.soniox.com/omnio/webrtc).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webrtc_url")]
        public string? WebrtcUrl { get; set; }

        /// <summary>
        /// The TURN servers through which the WebRTC peer connection of the client must relay its media, if the interaction uses the `webrtc` transport. Otherwise `null`. The client can pass the list unchanged as `iceServers` of the `RTCPeerConnection`. The credentials stay valid for longer than the maximum duration of the interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ice_servers")]
        public global::System.Collections.Generic.IList<global::Soniox.IceServer>? IceServers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateInteractionResponse" /> class.
        /// </summary>
        /// <param name="interactionId">
        /// The ID of the interaction.
        /// </param>
        /// <param name="model">
        /// The interaction model that the interaction runs.
        /// </param>
        /// <param name="wsUrl">
        /// The WebSocket URL that the client must open. The URL already contains the `interaction_id` of the interaction.
        /// </param>
        /// <param name="tempApiKey">
        /// The single-use temporary API key of the interaction. The client must pass the key when it opens `ws_url`, in the `Authorization` header or as a WebSocket subprotocol, and must not put the key in the URL. The key admits one connection, before `expires_at`.
        /// </param>
        /// <param name="maxDurationMs">
        /// The longest time that the interaction can stay connected, in milliseconds.
        /// </param>
        /// <param name="expiresAt">
        /// The time by which a client must connect. After this time, the temporary API key no longer admits a connection, and the server ends the interaction with the status `rejected` and the end reason `never_connected`.
        /// </param>
        /// <param name="resumedFrom">
        /// The ID of the interaction that this interaction continues, if the client created this interaction by resuming another one. Otherwise `null`.
        /// </param>
        /// <param name="webrtcUrl">
        /// The URL to which the client must send the SDP offer of its WebRTC peer connection, if the interaction uses the `webrtc` transport. Otherwise `null`. The client must send the offer with `POST`, and must authenticate the request with `temp_api_key` as a bearer token. The interaction also accepts a connection on `ws_url`, for a client whose WebRTC connection fails. See [WebRTC](https://docs.soniox.com/omnio/webrtc).
        /// </param>
        /// <param name="iceServers">
        /// The TURN servers through which the WebRTC peer connection of the client must relay its media, if the interaction uses the `webrtc` transport. Otherwise `null`. The client can pass the list unchanged as `iceServers` of the `RTCPeerConnection`. The credentials stay valid for longer than the maximum duration of the interaction.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateInteractionResponse(
            global::System.Guid interactionId,
            string model,
            string wsUrl,
            string tempApiKey,
            int maxDurationMs,
            global::System.DateTime expiresAt,
            global::System.Guid? resumedFrom,
            string? webrtcUrl,
            global::System.Collections.Generic.IList<global::Soniox.IceServer>? iceServers)
        {
            this.InteractionId = interactionId;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.WsUrl = wsUrl ?? throw new global::System.ArgumentNullException(nameof(wsUrl));
            this.TempApiKey = tempApiKey ?? throw new global::System.ArgumentNullException(nameof(tempApiKey));
            this.MaxDurationMs = maxDurationMs;
            this.ExpiresAt = expiresAt;
            this.ResumedFrom = resumedFrom;
            this.WebrtcUrl = webrtcUrl;
            this.IceServers = iceServers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateInteractionResponse" /> class.
        /// </summary>
        public CreateInteractionResponse()
        {
        }

    }
}