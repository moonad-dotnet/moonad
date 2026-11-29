using System;
using System.Collections.Generic;

namespace Moonad
{
    public readonly partial struct ValueOption<T>
    {
        public ValueOption<TResult> Bind<TResult>(Func<T, ValueOption<TResult>> binder) where TResult : struct =>
            Value.HasValue ? binder(Value.GetValueOrDefault()) : default;

        public bool Contains(T value) =>
            Value.HasValue && EqualityComparer<T>.Default.Equals(Value.GetValueOrDefault(), value);

        public int Count() =>
            Value.HasValue ? 1 : 0;

        public T DefaultValue(T defaultValue) =>
            Value.HasValue ? Value.GetValueOrDefault() : defaultValue;

        public T DefaultWith(Func<T> defaultFunc) =>
            Value.HasValue ? Value.GetValueOrDefault() : defaultFunc();

        public bool Exists(Func<T, bool> predicate) =>
            Value.HasValue && predicate(Value.GetValueOrDefault());

        public ValueOption<T> Filter(Func<T, bool> predicate) =>
            Value.HasValue && predicate(Value.GetValueOrDefault()) ? this : default;

        public TState Fold<TState>(Func<TState, T, TState> folder, TState state) =>
            Value.HasValue ? folder(state, Value.GetValueOrDefault()) : state;

        public TState FoldBack<TState>(Func<T, TState, TState> folder, TState state) =>
            Value.HasValue ? folder(Value.GetValueOrDefault(), state) : state;

        public bool ForAll(Func<T, bool> predicate) =>
            !Value.HasValue || predicate(Value.GetValueOrDefault());

        public T Get() =>
            Value.HasValue ? Value.GetValueOrDefault() : throw NoneValueException();

        public void Iter(Action<T> action)
        {
            if (Value.HasValue)
                action(Value.GetValueOrDefault());
        }

        public ValueOption<TResult> Map<TResult>(Func<T, TResult> mapping) where TResult : struct =>
            Value.HasValue ? ValueOption<TResult>.Some(mapping(Value.GetValueOrDefault())) : default;

        public ValueOption<TResult> Map2<T2, TResult>(ValueOption<T2> option2, Func<T, T2, TResult> mapping)
            where T2 : struct where TResult : struct =>
            Value.HasValue && option2.IsSome
                ? ValueOption<TResult>.Some(mapping(Value.GetValueOrDefault(), option2.Value.GetValueOrDefault()))
                : default;

        public ValueOption<TResult> Map3<T2, T3, TResult>(ValueOption<T2> option2, ValueOption<T3> option3, Func<T, T2, T3, TResult> mapping)
            where T2 : struct where T3 : struct where TResult : struct =>
            Value.HasValue && option2.IsSome && option3.IsSome
                ? ValueOption<TResult>.Some(mapping(Value.GetValueOrDefault(), option2.Value.GetValueOrDefault(), option3.Value.GetValueOrDefault()))
                : default;

        public void Match(Action<T> some, Action none)
        {
            if (Value.HasValue)
            {
                some(Value.GetValueOrDefault());
                return;
            }

            none();
        }

        public TResult Match<TResult>(Func<T, TResult> some, Func<TResult> none) =>
            Value.HasValue ? some(Value.GetValueOrDefault()) : none();

        public ValueOption<T> OrElse(ValueOption<T> ifNone) =>
            Value.HasValue ? this : ifNone;

        public ValueOption<T> OrElseWith(Func<ValueOption<T>> ifNoneFunc) =>
            Value.HasValue ? this : ifNoneFunc();

        public T[] ToArray() =>
            Value.HasValue ? [Value.GetValueOrDefault()] : [];

        public List<T> ToList() =>
            Value.HasValue ? [Value.GetValueOrDefault()] : [];
    }
}
