
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InteractionModel
    {
        /// <summary>
        /// The ID of the model, which the client sets as `model`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The display name of the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The Soniox voices of the model. The client sets the `id` of a voice as `voice`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Soniox.InteractionVoice> Voices { get; set; }

        /// <summary>
        /// The languages that the model supports. The client can set their codes in `language_hints` and `initial_language`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Soniox.Language> Languages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractionModel" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the model, which the client sets as `model`.
        /// </param>
        /// <param name="name">
        /// The display name of the model.
        /// </param>
        /// <param name="voices">
        /// The Soniox voices of the model. The client sets the `id` of a voice as `voice`.
        /// </param>
        /// <param name="languages">
        /// The languages that the model supports. The client can set their codes in `language_hints` and `initial_language`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InteractionModel(
            string id,
            string name,
            global::System.Collections.Generic.IList<global::Soniox.InteractionVoice> voices,
            global::System.Collections.Generic.IList<global::Soniox.Language> languages)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Voices = voices ?? throw new global::System.ArgumentNullException(nameof(voices));
            this.Languages = languages ?? throw new global::System.ArgumentNullException(nameof(languages));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractionModel" /> class.
        /// </summary>
        public InteractionModel()
        {
        }

    }
}