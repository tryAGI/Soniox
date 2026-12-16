#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Soniox.JsonConverters
{
    /// <inheritdoc />
    public class ToolsItemJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Soniox.ToolsItem>
    {
        /// <inheritdoc />
        public override global::Soniox.ToolsItem Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.CreateInteractionPayloadToolDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.CreateInteractionPayloadToolDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.CreateInteractionPayloadToolDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Soniox.FunctionTool? function = default;
            if (discriminator?.Type == global::Soniox.CreateInteractionPayloadToolDiscriminatorType.Function)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.FunctionTool), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.FunctionTool> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.FunctionTool)}");
                function = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Soniox.WebhookTool? webhook = default;
            if (discriminator?.Type == global::Soniox.CreateInteractionPayloadToolDiscriminatorType.Webhook)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.WebhookTool), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.WebhookTool> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.WebhookTool)}");
                webhook = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Soniox.McpServer? mcp = default;
            if (discriminator?.Type == global::Soniox.CreateInteractionPayloadToolDiscriminatorType.Mcp)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.McpServer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.McpServer> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.McpServer)}");
                mcp = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Soniox.ToolsItem(
                discriminator?.Type,
                function,

                webhook,

                mcp
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Soniox.ToolsItem value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsFunction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.FunctionTool), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.FunctionTool?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.FunctionTool).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickFunction(), typeInfo);
            }
            else if (value.IsWebhook)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.WebhookTool), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.WebhookTool?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.WebhookTool).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebhook(), typeInfo);
            }
            else if (value.IsMcp)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.McpServer), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.McpServer?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.McpServer).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMcp(), typeInfo);
            }
        }
    }
}