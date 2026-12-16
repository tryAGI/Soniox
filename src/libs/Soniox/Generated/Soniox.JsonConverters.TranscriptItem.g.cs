#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Soniox.JsonConverters
{
    /// <inheritdoc />
    public class TranscriptItemJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Soniox.TranscriptItem>
    {
        /// <inheritdoc />
        public override global::Soniox.TranscriptItem Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Soniox.TranscriptUserInput? userInput = default;
            if (discriminator?.Type == global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.UserInput)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptUserInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptUserInput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.TranscriptUserInput)}");
                userInput = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Soniox.TranscriptAgentOutput? agentOutput = default;
            if (discriminator?.Type == global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.AgentOutput)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptAgentOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptAgentOutput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.TranscriptAgentOutput)}");
                agentOutput = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Soniox.TranscriptAgentSilence? agentSilence = default;
            if (discriminator?.Type == global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.AgentSilence)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptAgentSilence), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptAgentSilence> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.TranscriptAgentSilence)}");
                agentSilence = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Soniox.TranscriptInterruption? interruption = default;
            if (discriminator?.Type == global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.Interruption)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptInterruption), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptInterruption> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.TranscriptInterruption)}");
                interruption = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Soniox.TranscriptEvent? @event = default;
            if (discriminator?.Type == global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.Event)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.TranscriptEvent)}");
                @event = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Soniox.TranscriptToolCall? toolCall = default;
            if (discriminator?.Type == global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.ToolCall)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptToolCall), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptToolCall> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.TranscriptToolCall)}");
                toolCall = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Soniox.TranscriptToolResult? toolResult = default;
            if (discriminator?.Type == global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType.ToolResult)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptToolResult), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptToolResult> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Soniox.TranscriptToolResult)}");
                toolResult = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Soniox.TranscriptItem(
                discriminator?.Type,
                userInput,

                agentOutput,

                agentSilence,

                interruption,

                @event,

                toolCall,

                toolResult
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Soniox.TranscriptItem value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsUserInput)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptUserInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptUserInput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.TranscriptUserInput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUserInput(), typeInfo);
            }
            else if (value.IsAgentOutput)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptAgentOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptAgentOutput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.TranscriptAgentOutput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAgentOutput(), typeInfo);
            }
            else if (value.IsAgentSilence)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptAgentSilence), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptAgentSilence?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.TranscriptAgentSilence).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAgentSilence(), typeInfo);
            }
            else if (value.IsInterruption)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptInterruption), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptInterruption?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.TranscriptInterruption).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInterruption(), typeInfo);
            }
            else if (value.IsEvent)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.TranscriptEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEvent(), typeInfo);
            }
            else if (value.IsToolCall)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptToolCall), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptToolCall?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.TranscriptToolCall).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickToolCall(), typeInfo);
            }
            else if (value.IsToolResult)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Soniox.TranscriptToolResult), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Soniox.TranscriptToolResult?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Soniox.TranscriptToolResult).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickToolResult(), typeInfo);
            }
        }
    }
}