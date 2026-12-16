#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Soniox.JsonConverters
{
    /// <inheritdoc />
    public class InteractionOpeningJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Soniox.InteractionOpening>
    {
        /// <inheritdoc />
        public override global::Soniox.InteractionOpening Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();
            var __jsonProps = new global::System.Collections.Generic.HashSet<string>();
            if (__jsonDocument.RootElement.ValueKind == global::System.Text.Json.JsonValueKind.Object)
            {
                foreach (var __jsonProp in __jsonDocument.RootElement.EnumerateObject())
                {
                    __jsonProps.Add(__jsonProp.Name);

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("mode")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("mode")) __score1++;
            if (__jsonProps.Contains("text")) __score1++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }

            global::Soniox.InteractionOpeningVariant1? interactionOpeningVariant1 = default;
            global::Soniox.InteractionOpeningVariant2? interactionOpeningVariant2 = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.InteractionOpeningVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.InteractionOpeningVariant1> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.InteractionOpeningVariant1).Name}");
                        interactionOpeningVariant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 1)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.InteractionOpeningVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.InteractionOpeningVariant2> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.InteractionOpeningVariant2).Name}");
                        interactionOpeningVariant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
            }

            if (interactionOpeningVariant1 == null && interactionOpeningVariant2 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.InteractionOpeningVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.InteractionOpeningVariant1> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.InteractionOpeningVariant1).Name}");
                    interactionOpeningVariant1 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (interactionOpeningVariant1 == null && interactionOpeningVariant2 == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.InteractionOpeningVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.InteractionOpeningVariant2> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.InteractionOpeningVariant2).Name}");
                    interactionOpeningVariant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            var __value = new global::Soniox.InteractionOpening(
                interactionOpeningVariant1,

                interactionOpeningVariant2
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Soniox.InteractionOpening value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsInteractionOpeningVariant1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.InteractionOpeningVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.InteractionOpeningVariant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.InteractionOpeningVariant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInteractionOpeningVariant1(), typeInfo);
            }
            else if (value.IsInteractionOpeningVariant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.InteractionOpeningVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.InteractionOpeningVariant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.InteractionOpeningVariant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInteractionOpeningVariant2(), typeInfo);
            }
        }
    }
}