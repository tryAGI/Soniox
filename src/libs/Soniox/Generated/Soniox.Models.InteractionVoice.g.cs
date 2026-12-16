
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InteractionVoice
    {
        /// <summary>
        /// The ID of the voice, which the client sets as `voice`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// A description of the voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// The gender of the voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gender")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.InteractionVoiceGenderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Soniox.InteractionVoiceGender Gender { get; set; }

        /// <summary>
        /// The perceived age of the speaker.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("age")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Soniox.JsonConverters.InteractionVoiceAgeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Soniox.InteractionVoiceAge Age { get; set; }

        /// <summary>
        /// The accent of the voice, for example `american` or `british`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Accent { get; set; }

        /// <summary>
        /// Tags that describe the uses that the voice suits, for example `narration` or `conversational`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_case")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> UseCase { get; set; }

        /// <summary>
        /// Tags that describe the sound of the voice, for example `warm` or `energetic`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("style")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Style { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractionVoice" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the voice, which the client sets as `voice`.
        /// </param>
        /// <param name="description">
        /// A description of the voice.
        /// </param>
        /// <param name="gender">
        /// The gender of the voice.
        /// </param>
        /// <param name="age">
        /// The perceived age of the speaker.
        /// </param>
        /// <param name="accent">
        /// The accent of the voice, for example `american` or `british`.
        /// </param>
        /// <param name="useCase">
        /// Tags that describe the uses that the voice suits, for example `narration` or `conversational`.
        /// </param>
        /// <param name="style">
        /// Tags that describe the sound of the voice, for example `warm` or `energetic`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InteractionVoice(
            string id,
            string description,
            global::Soniox.InteractionVoiceGender gender,
            global::Soniox.InteractionVoiceAge age,
            string accent,
            global::System.Collections.Generic.IList<string> useCase,
            global::System.Collections.Generic.IList<string> style)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Gender = gender;
            this.Age = age;
            this.Accent = accent ?? throw new global::System.ArgumentNullException(nameof(accent));
            this.UseCase = useCase ?? throw new global::System.ArgumentNullException(nameof(useCase));
            this.Style = style ?? throw new global::System.ArgumentNullException(nameof(style));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InteractionVoice" /> class.
        /// </summary>
        public InteractionVoice()
        {
        }

    }
}