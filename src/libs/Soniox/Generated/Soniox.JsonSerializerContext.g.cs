
#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Soniox.JsonConverters.VoiceModelStatusJsonConverter),

            typeof(global::Soniox.JsonConverters.VoiceModelStatusNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptionStatusJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptionStatusNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.TranslationConfigTypeJsonConverter),

            typeof(global::Soniox.JsonConverters.TranslationConfigTypeNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptionModeJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptionModeNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.TTSVoiceGenderJsonConverter),

            typeof(global::Soniox.JsonConverters.TTSVoiceGenderNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.TTSVoiceAgeJsonConverter),

            typeof(global::Soniox.JsonConverters.TTSVoiceAgeNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.TemporaryApiKeyUsageTypeJsonConverter),

            typeof(global::Soniox.JsonConverters.TemporaryApiKeyUsageTypeNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.UsageLogsSortJsonConverter),

            typeof(global::Soniox.JsonConverters.UsageLogsSortNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.GetUsageLogsPayloadSortJsonConverter),

            typeof(global::Soniox.JsonConverters.GetUsageLogsPayloadSortNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.ConcurrentStreamKindJsonConverter),

            typeof(global::Soniox.JsonConverters.ConcurrentStreamKindNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.ApiKeyPermissionJsonConverter),

            typeof(global::Soniox.JsonConverters.ApiKeyPermissionNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadToolDiscriminatorTypeJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadToolDiscriminatorTypeNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadInputAudioFormatJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadInputAudioFormatNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadOutputAudioFormatJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadOutputAudioFormatNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadTransportJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadTransportNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadHistoryVariant1ItemDiscriminatorTypeJsonConverter),

            typeof(global::Soniox.JsonConverters.CreateInteractionPayloadHistoryVariant1ItemDiscriminatorTypeNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionVoiceGenderJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionVoiceGenderNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionVoiceAgeJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionVoiceAgeNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionStatusJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionStatusNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionEndReasonJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionEndReasonNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.GetInteractionTranscriptResponseTranscriptItemDiscriminatorTypeJsonConverter),

            typeof(global::Soniox.JsonConverters.GetInteractionTranscriptResponseTranscriptItemDiscriminatorTypeNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptEventSourceJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptEventSourceNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptToolResultStatusJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptToolResultStatusNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.GetUsageLogsSort2JsonConverter),

            typeof(global::Soniox.JsonConverters.GetUsageLogsSort2NullableJsonConverter),

            typeof(global::Soniox.JsonConverters.GetConcurrentStreamsHistoryKind2JsonConverter),

            typeof(global::Soniox.JsonConverters.GetConcurrentStreamsHistoryKind2NullableJsonConverter),

            typeof(global::Soniox.JsonConverters.GetInteractionTranscriptSortJsonConverter),

            typeof(global::Soniox.JsonConverters.GetInteractionTranscriptSortNullableJsonConverter),

            typeof(global::Soniox.JsonConverters.ToolsItemJsonConverter),

            typeof(global::Soniox.JsonConverters.HistoryVariant1ItemJsonConverter),

            typeof(global::Soniox.JsonConverters.InteractionOpeningJsonConverter),

            typeof(global::Soniox.JsonConverters.TranscriptItemJsonConverter),

            typeof(global::Soniox.JsonConverters.AnyOfJsonConverter<global::Soniox.StructuredContext, string>),

            typeof(global::Soniox.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.Voice))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.VoiceModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.VoiceModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.VoiceModelStatus), TypeInfoPropertyName = "VoiceModelStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetVoicesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.Voice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetVoicesCountResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.RecomputeVoicePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetFilesPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.File))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetFilesCountResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetFilesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.File>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ApiError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.ApiErrorValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ApiErrorValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.UploadFilePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetTranscriptionsPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetTranscriptionsCountResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetTranscriptionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.Transcription>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.Transcription))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptionStatus), TypeInfoPropertyName = "TranscriptionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateTranscriptionPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranslationConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.AnyOf<global::Soniox.StructuredContext, string>), TypeInfoPropertyName = "AnyOfStructuredContextString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.StructuredContext))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.StructuredContextGeneralItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.StructuredContextGeneralItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.StructuredContextTranslationTerm>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.StructuredContextTranslationTerm))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranslationConfigType), TypeInfoPropertyName = "TranslationConfigType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptionTranscript))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.TranscriptionTranscriptToken>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptionTranscriptToken))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetModelsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.Model>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.Model))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.Language))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptionMode), TypeInfoPropertyName = "TranscriptionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.Language>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.TranslationTarget>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranslationTarget))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetTTSModelsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.TTSModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TTSModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.TTSVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TTSVoice))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TTSVoiceGender), TypeInfoPropertyName = "TTSVoiceGender2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TTSVoiceAge), TypeInfoPropertyName = "TTSVoiceAge2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TTSVoiceDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetSharedVoicesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.TTSVoiceDetails>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateTTSPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TTSApiError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateTemporaryApiKeyResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateTemporaryApiKeyPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TemporaryApiKeyUsageType), TypeInfoPropertyName = "TemporaryApiKeyUsageType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.UsageLogsSort), TypeInfoPropertyName = "UsageLogsSort2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetUsageLogsPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetUsageLogsPayloadSort), TypeInfoPropertyName = "GetUsageLogsPayloadSort2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetUsageLogsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.UsageLogEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.UsageLogEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetUsageSummaryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.UsageSummaryEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.UsageSummaryEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.DateTime>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetConcurrencyLimitsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ScopeValues))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CurrentValues))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.LimitValues))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetConcurrentStreamsHistoryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ConcurrentStreamKind), TypeInfoPropertyName = "ConcurrentStreamKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.ConcurrentStreamsHistoryEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ConcurrentStreamsHistoryEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetOrganizationResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetOrganizationBalanceResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetOrganizationMonthlyUsageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.ProjectMonthlyUsageEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ProjectMonthlyUsageEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetOrganizationUsageSummaryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.OrganizationUsageSummaryProject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.OrganizationUsageSummaryProject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetOrganizationLimitsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.RegionLimitsEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.RegionLimitsEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetOrganizationProjectsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.OrganizationProjectEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.OrganizationProjectEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetProjectApiKeysResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.ProjectApiKeyEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ProjectApiKeyEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateProjectApiKeyResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.ApiKeyPermission>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ApiKeyPermission), TypeInfoPropertyName = "ApiKeyPermission2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateProjectApiKeyPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.RecognitionContext))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionOpening), TypeInfoPropertyName = "InteractionOpening2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.ToolsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ToolsItem), TypeInfoPropertyName = "ToolsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.FunctionTool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.WebhookTool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.McpServer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionPayloadToolDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionPayloadToolDiscriminatorType), TypeInfoPropertyName = "CreateInteractionPayloadToolDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionPayloadInputAudioFormat), TypeInfoPropertyName = "CreateInteractionPayloadInputAudioFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionPayloadOutputAudioFormat), TypeInfoPropertyName = "CreateInteractionPayloadOutputAudioFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionPayloadTransport), TypeInfoPropertyName = "CreateInteractionPayloadTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.HistoryVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.HistoryVariant1Item), TypeInfoPropertyName = "HistoryVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptUserInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptAgentOutput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptAgentSilence))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptInterruption))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptToolCall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptToolResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionPayloadHistoryVariant1ItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType), TypeInfoPropertyName = "CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ResumeInteractionPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateInteractionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.IceServer>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.IceServer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionOpeningVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionOpeningVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.RecognitionContextItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.RecognitionContextItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetInteractionModelsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.InteractionModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.InteractionVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionVoice))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionVoiceGender), TypeInfoPropertyName = "InteractionVoiceGender2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionVoiceAge), TypeInfoPropertyName = "InteractionVoiceAge2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.ListInteractionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.InteractionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionStatus), TypeInfoPropertyName = "InteractionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionEndReason), TypeInfoPropertyName = "InteractionEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.InteractionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetInteractionTranscriptResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Soniox.TranscriptItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptItem), TypeInfoPropertyName = "TranscriptItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType), TypeInfoPropertyName = "GetInteractionTranscriptResponseTranscriptItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptEventSource), TypeInfoPropertyName = "TranscriptEventSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.TranscriptToolResultStatus), TypeInfoPropertyName = "TranscriptToolResultStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.UploadFileRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.CreateVoiceRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetUsageLogsSort2), TypeInfoPropertyName = "GetUsageLogsSort22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetConcurrentStreamsHistoryKind2), TypeInfoPropertyName = "GetConcurrentStreamsHistoryKind22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Soniox.GetInteractionTranscriptSort), TypeInfoPropertyName = "GetInteractionTranscriptSort2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.VoiceModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.Voice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.File>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.ApiErrorValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.Transcription>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.StructuredContextGeneralItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.StructuredContextTranslationTerm>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.TranscriptionTranscriptToken>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.Model>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.Language>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.TranslationTarget>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.TTSModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.TTSVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.TTSVoiceDetails>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.UsageLogEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.UsageSummaryEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.DateTime>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.ConcurrentStreamsHistoryEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.ProjectMonthlyUsageEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.OrganizationUsageSummaryProject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.RegionLimitsEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.OrganizationProjectEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.ProjectApiKeyEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.ApiKeyPermission>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.ToolsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.HistoryVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.IceServer>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.RecognitionContextItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.InteractionModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.InteractionVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.InteractionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Soniox.TranscriptItem>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}