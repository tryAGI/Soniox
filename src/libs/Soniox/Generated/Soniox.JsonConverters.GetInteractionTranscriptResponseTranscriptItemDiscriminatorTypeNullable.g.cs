#nullable enable

namespace Soniox.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetInteractionTranscriptResponseTranscriptItemDiscriminatorTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType?>
    {
        /// <inheritdoc />
        public override global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
