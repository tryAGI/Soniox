#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ToolsItem : global::System.IEquatable<ToolsItem>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadToolDiscriminatorType? Type { get; }

        /// <summary>
        /// A tool that the connected client runs. When Omnio calls the tool, the WebSocket server sends a `tool_call` message, and the client must answer with a `tool_result` message. If the client does not answer within `timeout_seconds`, the WebSocket server sends `tool_cancel`, and ends the call as failed.<br/>
        /// The name of a tool must not start with `snx_`, in any case. `parameters` must be nested at most 64 levels deep, and must not contain NaN or Infinity.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.FunctionTool? Function { get; init; }
#else
        public global::Soniox.FunctionTool? Function { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Function))]
#endif
        public bool IsFunction => Function != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.FunctionTool? value)
        {
            value = Function;
            return IsFunction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.FunctionTool PickFunction() => Function is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Function' but the value was {ToString()}.");

        /// <summary>
        /// A tool that the WebSocket server runs. For each call, the WebSocket server sends the arguments as the JSON body of a POST request to `url`. If the endpoint responds with a 2xx status and a JSON body, Omnio reads the body as the result of the tool. If the endpoint responds with an error status or a body that is not JSON, or does not respond within `timeout_seconds`, the WebSocket server ends the call as failed, and informs Omnio of the failure.<br/>
        /// The name of a tool must not start with `snx_`, in any case. `parameters` must be nested at most 64 levels deep, and must not contain NaN or Infinity. The client must not set `X-Soniox-` headers, which the server reserves.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.WebhookTool? Webhook { get; init; }
#else
        public global::Soniox.WebhookTool? Webhook { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Webhook))]
#endif
        public bool IsWebhook => Webhook != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebhook(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.WebhookTool? value)
        {
            value = Webhook;
            return IsWebhook;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.WebhookTool PickWebhook() => Webhook is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Webhook' but the value was {ToString()}.");

        /// <summary>
        /// A remote MCP server. When the interaction starts, the WebSocket server lists the tools of the MCP server with a `tools/list` request, and Omnio knows each tool as `{server_label}_{tool}`. The WebSocket server runs each call as a `tools/call` request, as for a webhook tool. If the WebSocket server cannot list the tools, or the MCP server does not list a tool of `allowed_tools`, the WebSocket server ends the interaction with the end reason `tool_setup_failed`.<br/>
        /// The label must not make the tool names start with `snx_`, in any case. The client must not set `X-Soniox-` headers, which the server reserves.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.McpServer? Mcp { get; init; }
#else
        public global::Soniox.McpServer? Mcp { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Mcp))]
#endif
        public bool IsMcp => Mcp != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcp(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.McpServer? value)
        {
            value = Mcp;
            return IsMcp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.McpServer PickMcp() => Mcp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Mcp' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ToolsItem(global::Soniox.FunctionTool value) => new ToolsItem((global::Soniox.FunctionTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.FunctionTool?(ToolsItem @this) => @this.Function;

        /// <summary>
        ///
        /// </summary>
        public ToolsItem(global::Soniox.FunctionTool? value)
        {
            Function = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ToolsItem FromFunction(global::Soniox.FunctionTool? value) => new ToolsItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ToolsItem(global::Soniox.WebhookTool value) => new ToolsItem((global::Soniox.WebhookTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.WebhookTool?(ToolsItem @this) => @this.Webhook;

        /// <summary>
        ///
        /// </summary>
        public ToolsItem(global::Soniox.WebhookTool? value)
        {
            Webhook = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ToolsItem FromWebhook(global::Soniox.WebhookTool? value) => new ToolsItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ToolsItem(global::Soniox.McpServer value) => new ToolsItem((global::Soniox.McpServer?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.McpServer?(ToolsItem @this) => @this.Mcp;

        /// <summary>
        ///
        /// </summary>
        public ToolsItem(global::Soniox.McpServer? value)
        {
            Mcp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ToolsItem FromMcp(global::Soniox.McpServer? value) => new ToolsItem(value);

        /// <summary>
        ///
        /// </summary>
        public ToolsItem(
            global::Soniox.CreateInteractionPayloadToolDiscriminatorType? type,
            global::Soniox.FunctionTool? function,
            global::Soniox.WebhookTool? webhook,
            global::Soniox.McpServer? mcp
            )
        {
            Type = type;

            Function = function;
            Webhook = webhook;
            Mcp = mcp;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Mcp as object ??
            Webhook as object ??
            Function as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Function?.ToString() ??
            Webhook?.ToString() ??
            Mcp?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFunction && !IsWebhook && !IsMcp || !IsFunction && IsWebhook && !IsMcp || !IsFunction && !IsWebhook && IsMcp;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Soniox.FunctionTool, TResult>? function = null,
            global::System.Func<global::Soniox.WebhookTool, TResult>? webhook = null,
            global::System.Func<global::Soniox.McpServer, TResult>? mcp = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0 && function != null)
            {
                return function(__value0);
            }
            else if (Webhook is { } __value1 && webhook != null)
            {
                return webhook(__value1);
            }
            else if (Mcp is { } __value2 && mcp != null)
            {
                return mcp(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Soniox.FunctionTool>? function = null,

            global::System.Action<global::Soniox.WebhookTool>? webhook = null,

            global::System.Action<global::Soniox.McpServer>? mcp = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0)
            {
                function?.Invoke(__value0);
            }
            else if (Webhook is { } __value1)
            {
                webhook?.Invoke(__value1);
            }
            else if (Mcp is { } __value2)
            {
                mcp?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Soniox.FunctionTool>? function = null,
            global::System.Action<global::Soniox.WebhookTool>? webhook = null,
            global::System.Action<global::Soniox.McpServer>? mcp = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0)
            {
                function?.Invoke(__value0);
            }
            else if (Webhook is { } __value1)
            {
                webhook?.Invoke(__value1);
            }
            else if (Mcp is { } __value2)
            {
                mcp?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Function,
                typeof(global::Soniox.FunctionTool),
                Webhook,
                typeof(global::Soniox.WebhookTool),
                Mcp,
                typeof(global::Soniox.McpServer),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ToolsItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Soniox.FunctionTool?>.Default.Equals(Function, other.Function) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.WebhookTool?>.Default.Equals(Webhook, other.Webhook) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.McpServer?>.Default.Equals(Mcp, other.Mcp)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ToolsItem obj1, ToolsItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ToolsItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ToolsItem obj1, ToolsItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ToolsItem o && Equals(o);
        }
    }
}
