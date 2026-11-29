using System;
using System.Collections.Generic;

namespace Moonad
{
    public abstract partial class Option<T>
    {
        public Option<TResult> Bind<TResult>(Func<T, Option<TResult>> binder) where TResult : notnull
        {
            if (this is not Some some)
                return Option<TResult>.None.Instance;

            return binder(some.Value) ?? Option<TResult>.None.Instance;
        }

        public bool Contains(T value) =>
            this is Some some && EqualityComparer<T>.Default.Equals(some.Value, value);

        public int Count() =>
            this is Some ? 1 : 0;

        public T DefaultValue(T defaultValue) =>
            this is Some some ? some.Value : defaultValue;

        public T DefaultWith(Func<T> defaultFunc) =>
            this is Some some ? some.Value : defaultFunc();

        public bool Exists(Func<T, bool> predicate) =>
            this is Some some && predicate(some.Value);

        public Option<T> Filter(Func<T, bool> predicate)
        {
            if (this is Some some && predicate(some.Value))
                return this;

            return None.Instance;
        }

        public TState Fold<TState>(Func<TState, T, TState> folder, TState state) =>
            this is Some some ? folder(state, some.Value) : state;

        public TState FoldBack<TState>(Func<T, TState, TState> folder, TState state) =>
            this is Some some ? folder(some.Value, state) : state;

        public bool ForAll(Func<T, bool> predicate) =>
            this is not Some some || predicate(some.Value);

        public T Get()
        {
            if (this is Some some)
                return some.Value;

            throw NoneValueException();
        }

        public void Iter(Action<T> action)
        {
            if (this is Some some)
                action(some.Value);
        }

        /// <summary>
        /// Applies <paramref name="mapping"/> to the value of a <see cref="Some"/> instance.
        /// A <c>null</c> returned by <paramref name="mapping"/> results in <see cref="None"/>.
        /// </summary>
        public Option<TResult> Map<TResult>(Func<T, TResult> mapping) where TResult : notnull
        {
            if (this is Some some)
                return mapping(some.Value);

            return Option<TResult>.None.Instance;
        }

        public Option<TResult> Map2<T2, TResult>(Option<T2> option2, Func<T, T2, TResult> mapping)
            where T2 : notnull where TResult : notnull
        {
            if (this is Some some && option2 is Option<T2>.Some some2)
                return mapping(some.Value, some2.Value);

            return Option<TResult>.None.Instance;
        }

        public Option<TResult> Map3<T2, T3, TResult>(Option<T2> option2, Option<T3> option3, Func<T, T2, T3, TResult> mapping)
            where T2 : notnull where T3 : notnull where TResult : notnull
        {
            if (this is Some some && option2 is Option<T2>.Some some2 && option3 is Option<T3>.Some some3)
                return mapping(some.Value, some2.Value, some3.Value);

            return Option<TResult>.None.Instance;
        }

        public void Match(Action<T> some, Action none)
        {
            if (this is Some s)
            {
                some(s.Value);
                return;
            }

            none();
        }

        public TResult Match<TResult>(Func<T, TResult> some, Func<TResult> none) =>
            this is Some s ? some(s.Value) : none();

        public Option<T> OrElse(Option<T> ifNone) =>
            this is Some ? this : ifNone;

        public Option<T> OrElseWith(Func<Option<T>> ifNoneFunc) =>
            this is Some ? this : ifNoneFunc();

        public T[] ToArray() =>
            this is Some some ? [some.Value] : [];

        public List<T> ToList() =>
            this is Some some ? [some.Value] : [];
    }
}
