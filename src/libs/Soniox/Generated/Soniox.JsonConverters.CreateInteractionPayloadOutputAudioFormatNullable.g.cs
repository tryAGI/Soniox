#nullable enable

namespace Soniox.JsonConverters
{
    /// <inheritdoc />
    public sealed class CreateInteractionPayloadOutputAudioFormatNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Soniox.CreateInteractionPayloadOutputAudioFormat?>
    {
        /// <inheritdoc />
        public override global::Soniox.CreateInteractionPayloadOutputAudioFormat? Read(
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
                        return global::Soniox.CreateInteractionPayloadOutputAudioFormatExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Soniox.CreateInteractionPayloadOutputAudioFormat)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Soniox.CreateInteractionPayloadOutputAudioFormat?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Soniox.CreateInteractionPayloadOutputAudioFormat? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Soniox.CreateInteractionPayloadOutputAudioFormatExtensions.ToValueString(value.Value));
            }
        }
    }
}
