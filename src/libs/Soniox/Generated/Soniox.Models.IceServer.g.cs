
#nullable enable

namespace Soniox
{
    /// <summary>
    /// A TURN server, in the shape of an entry of `iceServers` of an `RTCPeerConnection`.
    /// </summary>
    public sealed partial class IceServer
    {
        /// <summary>
        /// The URLs of the TURN server, for UDP, TCP and TLS.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("urls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Urls { get; set; }

        /// <summary>
        /// The username of the TURN credential.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("username")]
        public string? Username { get; set; }

        /// <summary>
        /// The password of the TURN credential.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credential")]
        public string? Credential { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IceServer" /> class.
        /// </summary>
        /// <param name="urls">
        /// The URLs of the TURN server, for UDP, TCP and TLS.
        /// </param>
        /// <param name="username">
        /// The username of the TURN credential.
        /// </param>
        /// <param name="credential">
        /// The password of the TURN credential.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IceServer(
            global::System.Collections.Generic.IList<string> urls,
            string? username,
            string? credential)
        {
            this.Urls = urls ?? throw new global::System.ArgumentNullException(nameof(urls));
            this.Username = username;
            this.Credential = credential;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IceServer" /> class.
        /// </summary>
        public IceServer()
        {
        }

    }
}