
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.Voice? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.VoiceModel>? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.VoiceModel? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.VoiceModelStatus? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetVoicesResponse? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.Voice>? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetVoicesCountResponse? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.RecomputeVoicePayload? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetFilesPayload? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.File? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetFilesCountResponse? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetFilesResponse? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.File>? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ApiError? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.ApiErrorValidationError>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ApiErrorValidationError? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.UploadFilePayload? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetTranscriptionsPayload? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetTranscriptionsCountResponse? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetTranscriptionsResponse? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.Transcription>? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.Transcription? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptionStatus? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateTranscriptionPayload? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranslationConfig? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.AnyOf<global::Soniox.StructuredContext, string>? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.StructuredContext? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.StructuredContextGeneralItem>? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.StructuredContextGeneralItem? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.StructuredContextTranslationTerm>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.StructuredContextTranslationTerm? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranslationConfigType? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptionTranscript? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.TranscriptionTranscriptToken>? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptionTranscriptToken? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetModelsResponse? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.Model>? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.Model? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.Language? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptionMode? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.Language>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.TranslationTarget>? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranslationTarget? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetTTSModelsResponse? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.TTSModel>? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TTSModel? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.TTSVoice>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TTSVoice? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TTSVoiceGender? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TTSVoiceAge? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TTSVoiceDetails? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetSharedVoicesResponse? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.TTSVoiceDetails>? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateTTSPayload? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TTSApiError? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateTemporaryApiKeyResponse? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateTemporaryApiKeyPayload? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TemporaryApiKeyUsageType? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.UsageLogsSort? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetUsageLogsPayload? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetUsageLogsPayloadSort? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetUsageLogsResponse? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.UsageLogEntry>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.UsageLogEntry? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetUsageSummaryResponse? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.UsageSummaryEntry? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.UsageSummaryEntry>? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.DateTime>? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetConcurrencyLimitsResponse? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ScopeValues? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CurrentValues? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.LimitValues? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetConcurrentStreamsHistoryResponse? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ConcurrentStreamKind? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.ConcurrentStreamsHistoryEntry>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ConcurrentStreamsHistoryEntry? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetOrganizationResponse? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetOrganizationBalanceResponse? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetOrganizationMonthlyUsageResponse? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.ProjectMonthlyUsageEntry>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ProjectMonthlyUsageEntry? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetOrganizationUsageSummaryResponse? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.OrganizationUsageSummaryProject>? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.OrganizationUsageSummaryProject? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetOrganizationLimitsResponse? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.RegionLimitsEntry>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.RegionLimitsEntry? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetOrganizationProjectsResponse? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.OrganizationProjectEntry>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.OrganizationProjectEntry? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetProjectApiKeysResponse? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.ProjectApiKeyEntry>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ProjectApiKeyEntry? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateProjectApiKeyResponse? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.ApiKeyPermission>? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ApiKeyPermission? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateProjectApiKeyPayload? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayload? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.RecognitionContext? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionOpening? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.ToolsItem>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ToolsItem? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.FunctionTool? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.WebhookTool? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.McpServer? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadToolDiscriminator? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadToolDiscriminatorType? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadInputAudioFormat? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadOutputAudioFormat? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadTransport? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.HistoryVariant1Item>? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.HistoryVariant1Item? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptUserInput? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptAgentOutput? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptAgentSilence? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptInterruption? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptEvent? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptToolCall? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptToolResult? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadHistoryVariant1ItemDiscriminator? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ResumeInteractionPayload? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionResponse? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.IceServer>? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.IceServer? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionOpeningVariant1? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionOpeningVariant2? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.RecognitionContextItem>? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.RecognitionContextItem? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetInteractionModelsResponse? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.InteractionModel>? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionModel? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.InteractionVoice>? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionVoice? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionVoiceGender? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionVoiceAge? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.ListInteractionsResponse? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.InteractionSummary>? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionSummary? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionStatus? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionEndReason? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionResponse? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetInteractionTranscriptResponse? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Soniox.TranscriptItem>? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptItem? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminator? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetInteractionTranscriptResponseTranscriptItemDiscriminatorType? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptEventSource? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptToolResultStatus? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.UploadFileRequest? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateVoiceRequest? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetUsageLogsSort2? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetConcurrentStreamsHistoryKind2? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.GetInteractionTranscriptSort? Type165 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.VoiceModel>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.Voice>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.File>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.ApiErrorValidationError>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.Transcription>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.StructuredContextGeneralItem>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.StructuredContextTranslationTerm>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.TranscriptionTranscriptToken>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.Model>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.Language>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.TranslationTarget>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.TTSModel>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.TTSVoice>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.TTSVoiceDetails>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.UsageLogEntry>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.UsageSummaryEntry>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.DateTime>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.ConcurrentStreamsHistoryEntry>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.ProjectMonthlyUsageEntry>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.OrganizationUsageSummaryProject>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.RegionLimitsEntry>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.OrganizationProjectEntry>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.ProjectApiKeyEntry>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.ApiKeyPermission>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.ToolsItem>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.HistoryVariant1Item>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.IceServer>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.RecognitionContextItem>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.InteractionModel>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.InteractionVoice>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.InteractionSummary>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Soniox.TranscriptItem>? ListType33 { get; set; }
    }
}