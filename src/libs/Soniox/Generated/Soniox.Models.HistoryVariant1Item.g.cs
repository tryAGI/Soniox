#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Soniox
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct HistoryVariant1Item : global::System.IEquatable<HistoryVariant1Item>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Soniox.CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType? Type { get; }

        /// <summary>
        /// The input of the user, spoken or typed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.TranscriptUserInput? UserInput { get; init; }
#else
        public global::Soniox.TranscriptUserInput? UserInput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserInput))]
#endif
        public bool IsUserInput => UserInput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserInput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.TranscriptUserInput? value)
        {
            value = UserInput;
            return IsUserInput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptUserInput PickUserInput() => UserInput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserInput' but the value was {ToString()}.");

        /// <summary>
        /// Omnio's output.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.TranscriptAgentOutput? AgentOutput { get; init; }
#else
        public global::Soniox.TranscriptAgentOutput? AgentOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentOutput))]
#endif
        public bool IsAgentOutput => AgentOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.TranscriptAgentOutput? value)
        {
            value = AgentOutput;
            return IsAgentOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptAgentOutput PickAgentOutput() => AgentOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentOutput' but the value was {ToString()}.");

        /// <summary>
        /// A point where Omnio chose to stay silent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.TranscriptAgentSilence? AgentSilence { get; init; }
#else
        public global::Soniox.TranscriptAgentSilence? AgentSilence { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentSilence))]
#endif
        public bool IsAgentSilence => AgentSilence != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentSilence(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.TranscriptAgentSilence? value)
        {
            value = AgentSilence;
            return IsAgentSilence;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptAgentSilence PickAgentSilence() => AgentSilence is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentSilence' but the value was {ToString()}.");

        /// <summary>
        /// The user talked over Omnio's output at this point, after part of the output had played.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.TranscriptInterruption? Interruption { get; init; }
#else
        public global::Soniox.TranscriptInterruption? Interruption { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Interruption))]
#endif
        public bool IsInterruption => Interruption != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInterruption(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.TranscriptInterruption? value)
        {
            value = Interruption;
            return IsInterruption;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptInterruption PickInterruption() => Interruption is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Interruption' but the value was {ToString()}.");

        /// <summary>
        /// An `event` message that the client sent, which reports an action of the user other than speech (`user`), or an event that happened elsewhere (`system`).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.TranscriptEvent? Event { get; init; }
#else
        public global::Soniox.TranscriptEvent? Event { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Event))]
#endif
        public bool IsEvent => Event != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEvent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.TranscriptEvent? value)
        {
            value = Event;
            return IsEvent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptEvent PickEvent() => Event is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Event' but the value was {ToString()}.");

        /// <summary>
        /// A call that Omnio made to a tool.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.TranscriptToolCall? ToolCall { get; init; }
#else
        public global::Soniox.TranscriptToolCall? ToolCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolCall))]
#endif
        public bool IsToolCall => ToolCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.TranscriptToolCall? value)
        {
            value = ToolCall;
            return IsToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptToolCall PickToolCall() => ToolCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolCall' but the value was {ToString()}.");

        /// <summary>
        /// The outcome of a tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.TranscriptToolResult? ToolResult { get; init; }
#else
        public global::Soniox.TranscriptToolResult? ToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolResult))]
#endif
        public bool IsToolResult => ToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.TranscriptToolResult? value)
        {
            value = ToolResult;
            return IsToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.TranscriptToolResult PickToolResult() => ToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolResult' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator HistoryVariant1Item(global::Soniox.TranscriptUserInput value) => new HistoryVariant1Item((global::Soniox.TranscriptUserInput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.TranscriptUserInput?(HistoryVariant1Item @this) => @this.UserInput;

        /// <summary>
        ///
        /// </summary>
        public HistoryVariant1Item(global::Soniox.TranscriptUserInput? value)
        {
            UserInput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static HistoryVariant1Item FromUserInput(global::Soniox.TranscriptUserInput? value) => new HistoryVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator HistoryVariant1Item(global::Soniox.TranscriptAgentOutput value) => new HistoryVariant1Item((global::Soniox.TranscriptAgentOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.TranscriptAgentOutput?(HistoryVariant1Item @this) => @this.AgentOutput;

        /// <summary>
        ///
        /// </summary>
        public HistoryVariant1Item(global::Soniox.TranscriptAgentOutput? value)
        {
            AgentOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static HistoryVariant1Item FromAgentOutput(global::Soniox.TranscriptAgentOutput? value) => new HistoryVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator HistoryVariant1Item(global::Soniox.TranscriptAgentSilence value) => new HistoryVariant1Item((global::Soniox.TranscriptAgentSilence?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.TranscriptAgentSilence?(HistoryVariant1Item @this) => @this.AgentSilence;

        /// <summary>
        ///
        /// </summary>
        public HistoryVariant1Item(global::Soniox.TranscriptAgentSilence? value)
        {
            AgentSilence = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static HistoryVariant1Item FromAgentSilence(global::Soniox.TranscriptAgentSilence? value) => new HistoryVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator HistoryVariant1Item(global::Soniox.TranscriptInterruption value) => new HistoryVariant1Item((global::Soniox.TranscriptInterruption?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.TranscriptInterruption?(HistoryVariant1Item @this) => @this.Interruption;

        /// <summary>
        ///
        /// </summary>
        public HistoryVariant1Item(global::Soniox.TranscriptInterruption? value)
        {
            Interruption = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static HistoryVariant1Item FromInterruption(global::Soniox.TranscriptInterruption? value) => new HistoryVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator HistoryVariant1Item(global::Soniox.TranscriptEvent value) => new HistoryVariant1Item((global::Soniox.TranscriptEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.TranscriptEvent?(HistoryVariant1Item @this) => @this.Event;

        /// <summary>
        ///
        /// </summary>
        public HistoryVariant1Item(global::Soniox.TranscriptEvent? value)
        {
            Event = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static HistoryVariant1Item FromEvent(global::Soniox.TranscriptEvent? value) => new HistoryVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator HistoryVariant1Item(global::Soniox.TranscriptToolCall value) => new HistoryVariant1Item((global::Soniox.TranscriptToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.TranscriptToolCall?(HistoryVariant1Item @this) => @this.ToolCall;

        /// <summary>
        ///
        /// </summary>
        public HistoryVariant1Item(global::Soniox.TranscriptToolCall? value)
        {
            ToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static HistoryVariant1Item FromToolCall(global::Soniox.TranscriptToolCall? value) => new HistoryVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator HistoryVariant1Item(global::Soniox.TranscriptToolResult value) => new HistoryVariant1Item((global::Soniox.TranscriptToolResult?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.TranscriptToolResult?(HistoryVariant1Item @this) => @this.ToolResult;

        /// <summary>
        ///
        /// </summary>
        public HistoryVariant1Item(global::Soniox.TranscriptToolResult? value)
        {
            ToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static HistoryVariant1Item FromToolResult(global::Soniox.TranscriptToolResult? value) => new HistoryVariant1Item(value);

        /// <summary>
        ///
        /// </summary>
        public HistoryVariant1Item(
            global::Soniox.CreateInteractionPayloadHistoryVariant1ItemDiscriminatorType? type,
            global::Soniox.TranscriptUserInput? userInput,
            global::Soniox.TranscriptAgentOutput? agentOutput,
            global::Soniox.TranscriptAgentSilence? agentSilence,
            global::Soniox.TranscriptInterruption? interruption,
            global::Soniox.TranscriptEvent? @event,
            global::Soniox.TranscriptToolCall? toolCall,
            global::Soniox.TranscriptToolResult? toolResult
            )
        {
            Type = type;

            UserInput = userInput;
            AgentOutput = agentOutput;
            AgentSilence = agentSilence;
            Interruption = interruption;
            Event = @event;
            ToolCall = toolCall;
            ToolResult = toolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ToolResult as object ??
            ToolCall as object ??
            Event as object ??
            Interruption as object ??
            AgentSilence as object ??
            AgentOutput as object ??
            UserInput as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UserInput?.ToString() ??
            AgentOutput?.ToString() ??
            AgentSilence?.ToString() ??
            Interruption?.ToString() ??
            Event?.ToString() ??
            ToolCall?.ToString() ??
            ToolResult?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUserInput && !IsAgentOutput && !IsAgentSilence && !IsInterruption && !IsEvent && !IsToolCall && !IsToolResult || !IsUserInput && IsAgentOutput && !IsAgentSilence && !IsInterruption && !IsEvent && !IsToolCall && !IsToolResult || !IsUserInput && !IsAgentOutput && IsAgentSilence && !IsInterruption && !IsEvent && !IsToolCall && !IsToolResult || !IsUserInput && !IsAgentOutput && !IsAgentSilence && IsInterruption && !IsEvent && !IsToolCall && !IsToolResult || !IsUserInput && !IsAgentOutput && !IsAgentSilence && !IsInterruption && IsEvent && !IsToolCall && !IsToolResult || !IsUserInput && !IsAgentOutput && !IsAgentSilence && !IsInterruption && !IsEvent && IsToolCall && !IsToolResult || !IsUserInput && !IsAgentOutput && !IsAgentSilence && !IsInterruption && !IsEvent && !IsToolCall && IsToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Soniox.TranscriptUserInput, TResult>? userInput = null,
            global::System.Func<global::Soniox.TranscriptAgentOutput, TResult>? agentOutput = null,
            global::System.Func<global::Soniox.TranscriptAgentSilence, TResult>? agentSilence = null,
            global::System.Func<global::Soniox.TranscriptInterruption, TResult>? interruption = null,
            global::System.Func<global::Soniox.TranscriptEvent, TResult>? @event = null,
            global::System.Func<global::Soniox.TranscriptToolCall, TResult>? toolCall = null,
            global::System.Func<global::Soniox.TranscriptToolResult, TResult>? toolResult = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserInput is { } __value0 && userInput != null)
            {
                return userInput(__value0);
            }
            else if (AgentOutput is { } __value1 && agentOutput != null)
            {
                return agentOutput(__value1);
            }
            else if (AgentSilence is { } __value2 && agentSilence != null)
            {
                return agentSilence(__value2);
            }
            else if (Interruption is { } __value3 && interruption != null)
            {
                return interruption(__value3);
            }
            else if (Event is { } __value4 && @event != null)
            {
                return @event(__value4);
            }
            else if (ToolCall is { } __value5 && toolCall != null)
            {
                return toolCall(__value5);
            }
            else if (ToolResult is { } __value6 && toolResult != null)
            {
                return toolResult(__value6);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Soniox.TranscriptUserInput>? userInput = null,

            global::System.Action<global::Soniox.TranscriptAgentOutput>? agentOutput = null,

            global::System.Action<global::Soniox.TranscriptAgentSilence>? agentSilence = null,

            global::System.Action<global::Soniox.TranscriptInterruption>? interruption = null,

            global::System.Action<global::Soniox.TranscriptEvent>? @event = null,

            global::System.Action<global::Soniox.TranscriptToolCall>? toolCall = null,

            global::System.Action<global::Soniox.TranscriptToolResult>? toolResult = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserInput is { } __value0)
            {
                userInput?.Invoke(__value0);
            }
            else if (AgentOutput is { } __value1)
            {
                agentOutput?.Invoke(__value1);
            }
            else if (AgentSilence is { } __value2)
            {
                agentSilence?.Invoke(__value2);
            }
            else if (Interruption is { } __value3)
            {
                interruption?.Invoke(__value3);
            }
            else if (Event is { } __value4)
            {
                @event?.Invoke(__value4);
            }
            else if (ToolCall is { } __value5)
            {
                toolCall?.Invoke(__value5);
            }
            else if (ToolResult is { } __value6)
            {
                toolResult?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Soniox.TranscriptUserInput>? userInput = null,
            global::System.Action<global::Soniox.TranscriptAgentOutput>? agentOutput = null,
            global::System.Action<global::Soniox.TranscriptAgentSilence>? agentSilence = null,
            global::System.Action<global::Soniox.TranscriptInterruption>? interruption = null,
            global::System.Action<global::Soniox.TranscriptEvent>? @event = null,
            global::System.Action<global::Soniox.TranscriptToolCall>? toolCall = null,
            global::System.Action<global::Soniox.TranscriptToolResult>? toolResult = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserInput is { } __value0)
            {
                userInput?.Invoke(__value0);
            }
            else if (AgentOutput is { } __value1)
            {
                agentOutput?.Invoke(__value1);
            }
            else if (AgentSilence is { } __value2)
            {
                agentSilence?.Invoke(__value2);
            }
            else if (Interruption is { } __value3)
            {
                interruption?.Invoke(__value3);
            }
            else if (Event is { } __value4)
            {
                @event?.Invoke(__value4);
            }
            else if (ToolCall is { } __value5)
            {
                toolCall?.Invoke(__value5);
            }
            else if (ToolResult is { } __value6)
            {
                toolResult?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                UserInput,
                typeof(global::Soniox.TranscriptUserInput),
                AgentOutput,
                typeof(global::Soniox.TranscriptAgentOutput),
                AgentSilence,
                typeof(global::Soniox.TranscriptAgentSilence),
                Interruption,
                typeof(global::Soniox.TranscriptInterruption),
                Event,
                typeof(global::Soniox.TranscriptEvent),
                ToolCall,
                typeof(global::Soniox.TranscriptToolCall),
                ToolResult,
                typeof(global::Soniox.TranscriptToolResult),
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
        public bool Equals(HistoryVariant1Item other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Soniox.TranscriptUserInput?>.Default.Equals(UserInput, other.UserInput) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.TranscriptAgentOutput?>.Default.Equals(AgentOutput, other.AgentOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.TranscriptAgentSilence?>.Default.Equals(AgentSilence, other.AgentSilence) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.TranscriptInterruption?>.Default.Equals(Interruption, other.Interruption) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.TranscriptEvent?>.Default.Equals(Event, other.Event) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.TranscriptToolCall?>.Default.Equals(ToolCall, other.ToolCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.TranscriptToolResult?>.Default.Equals(ToolResult, other.ToolResult)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(HistoryVariant1Item obj1, HistoryVariant1Item obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<HistoryVariant1Item>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(HistoryVariant1Item obj1, HistoryVariant1Item obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is HistoryVariant1Item o && Equals(o);
        }
    }
}
