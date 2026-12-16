
#nullable enable

namespace Soniox
{
    /// <summary>
    /// The configuration that the interaction runs with, as the server stored it when it created the interaction. The configuration is not a copy of the request body that created the interaction.<br/>
    /// The configuration holds the fields of the create request that configure Omnio, such as `instructions`, `voice`, `recognition_context`, `language_hints`, `opening`, `tools`, `timezone`, the typing and event fields, and the audio fields. For each field that the client left out, the configuration holds the default value. For example, for a raw input format without `input_sample_rate`, the configuration holds `16000`. The configuration also holds `version`, a number that identifies the format of the stored configuration. Clients should ignore fields they do not recognize.<br/>
    /// The configuration does not hold `model`, `max_duration_ms` and `client_reference_id`, which the response returns as top-level fields, nor `connect_timeout_ms`, `history` and `initial_state`.<br/>
    /// The server masks the `url` and the value of each header of every `webhook` tool and `mcp` server, by replacing each with a run of `*` characters of the same length. The server keeps the names of the headers, and does not mask `function` tools.
    /// </summary>
    public sealed partial class InteractionResponseConfig
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}