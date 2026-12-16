#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Soniox
{
    /// <summary>
    /// The party that speaks first when the interaction starts.<br/>
    /// - `user`: The user speaks first, and Omnio responds when the user addresses Omnio.<br/>
    /// - `agent`: Omnio speaks first. If the client sets `text`, Omnio speaks the text word for word. Otherwise Omnio writes its own opening, which in a resumed interaction picks the conversation back up where it left off.<br/>
    /// A resumed interaction opens as its own `opening` specifies, regardless of the party that spoke last in the conversation it resumes.
    /// </summary>
    public readonly partial struct InteractionOpening : global::System.IEquatable<InteractionOpening>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.InteractionOpeningVariant1? InteractionOpeningVariant1 { get; init; }
#else
        public global::Soniox.InteractionOpeningVariant1? InteractionOpeningVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InteractionOpeningVariant1))]
#endif
        public bool IsInteractionOpeningVariant1 => InteractionOpeningVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInteractionOpeningVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.InteractionOpeningVariant1? value)
        {
            value = InteractionOpeningVariant1;
            return IsInteractionOpeningVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionOpeningVariant1 PickInteractionOpeningVariant1() => InteractionOpeningVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InteractionOpeningVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Soniox.InteractionOpeningVariant2? InteractionOpeningVariant2 { get; init; }
#else
        public global::Soniox.InteractionOpeningVariant2? InteractionOpeningVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InteractionOpeningVariant2))]
#endif
        public bool IsInteractionOpeningVariant2 => InteractionOpeningVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInteractionOpeningVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Soniox.InteractionOpeningVariant2? value)
        {
            value = InteractionOpeningVariant2;
            return IsInteractionOpeningVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Soniox.InteractionOpeningVariant2 PickInteractionOpeningVariant2() => InteractionOpeningVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InteractionOpeningVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator InteractionOpening(global::Soniox.InteractionOpeningVariant1 value) => new InteractionOpening((global::Soniox.InteractionOpeningVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.InteractionOpeningVariant1?(InteractionOpening @this) => @this.InteractionOpeningVariant1;

        /// <summary>
        ///
        /// </summary>
        public InteractionOpening(global::Soniox.InteractionOpeningVariant1? value)
        {
            InteractionOpeningVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InteractionOpening FromInteractionOpeningVariant1(global::Soniox.InteractionOpeningVariant1? value) => new InteractionOpening(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator InteractionOpening(global::Soniox.InteractionOpeningVariant2 value) => new InteractionOpening((global::Soniox.InteractionOpeningVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Soniox.InteractionOpeningVariant2?(InteractionOpening @this) => @this.InteractionOpeningVariant2;

        /// <summary>
        ///
        /// </summary>
        public InteractionOpening(global::Soniox.InteractionOpeningVariant2? value)
        {
            InteractionOpeningVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InteractionOpening FromInteractionOpeningVariant2(global::Soniox.InteractionOpeningVariant2? value) => new InteractionOpening(value);

        /// <summary>
        ///
        /// </summary>
        public InteractionOpening(
            global::Soniox.InteractionOpeningVariant1? interactionOpeningVariant1,
            global::Soniox.InteractionOpeningVariant2? interactionOpeningVariant2
            )
        {
            InteractionOpeningVariant1 = interactionOpeningVariant1;
            InteractionOpeningVariant2 = interactionOpeningVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            InteractionOpeningVariant2 as object ??
            InteractionOpeningVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            InteractionOpeningVariant1?.ToString() ??
            InteractionOpeningVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsInteractionOpeningVariant1 && !IsInteractionOpeningVariant2 || !IsInteractionOpeningVariant1 && IsInteractionOpeningVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Soniox.InteractionOpeningVariant1, TResult>? interactionOpeningVariant1 = null,
            global::System.Func<global::Soniox.InteractionOpeningVariant2, TResult>? interactionOpeningVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InteractionOpeningVariant1 is { } __value0 && interactionOpeningVariant1 != null)
            {
                return interactionOpeningVariant1(__value0);
            }
            else if (InteractionOpeningVariant2 is { } __value1 && interactionOpeningVariant2 != null)
            {
                return interactionOpeningVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Soniox.InteractionOpeningVariant1>? interactionOpeningVariant1 = null,

            global::System.Action<global::Soniox.InteractionOpeningVariant2>? interactionOpeningVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InteractionOpeningVariant1 is { } __value0)
            {
                interactionOpeningVariant1?.Invoke(__value0);
            }
            else if (InteractionOpeningVariant2 is { } __value1)
            {
                interactionOpeningVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Soniox.InteractionOpeningVariant1>? interactionOpeningVariant1 = null,
            global::System.Action<global::Soniox.InteractionOpeningVariant2>? interactionOpeningVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InteractionOpeningVariant1 is { } __value0)
            {
                interactionOpeningVariant1?.Invoke(__value0);
            }
            else if (InteractionOpeningVariant2 is { } __value1)
            {
                interactionOpeningVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                InteractionOpeningVariant1,
                typeof(global::Soniox.InteractionOpeningVariant1),
                InteractionOpeningVariant2,
                typeof(global::Soniox.InteractionOpeningVariant2),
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
        public bool Equals(InteractionOpening other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Soniox.InteractionOpeningVariant1?>.Default.Equals(InteractionOpeningVariant1, other.InteractionOpeningVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Soniox.InteractionOpeningVariant2?>.Default.Equals(InteractionOpeningVariant2, other.InteractionOpeningVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(InteractionOpening obj1, InteractionOpening obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<InteractionOpening>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(InteractionOpening obj1, InteractionOpening obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is InteractionOpening o && Equals(o);
        }
    }
}
