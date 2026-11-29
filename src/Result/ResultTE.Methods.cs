using System;
using System.Collections.Generic;

namespace Moonad
{
    public readonly partial struct Result<TResult, TError>
    {
        public Result<U, TError> Bind<U>(Func<TResult, Result<U, TError>> binder) where U : notnull =>
            IsOk ? binder(_resultValue) : Result<U, TError>.Error(_resultError);

        public bool Contains(TResult value) =>
            IsOk && EqualityComparer<TResult>.Default.Equals(_resultValue, value);

        public int Count() =>
            IsOk ? 1 : 0;

        public TResult DefaultValue(TResult defaultValue) =>
            IsOk ? _resultValue : defaultValue;

        public TResult DefaultWith(Func<TError, TResult> defaultFunc) =>
            IsOk ? _resultValue : defaultFunc(_resultError);

        public bool Exists(Func<TResult, bool> predicate) =>
            IsOk && predicate(_resultValue);

        public TState Fold<TState>(Func<TState, TResult, TState> folder, TState state) =>
            IsOk ? folder(state, _resultValue) : state;

        public TState FoldBack<TState>(Func<TResult, TState, TState> folder, TState state) =>
            IsOk ? folder(_resultValue, state) : state;

        public bool ForAll(Func<TResult, bool> predicate) =>
            !IsOk || predicate(_resultValue);

        public void Iter(Action<TResult> action)
        {
            if (IsOk)
                action(_resultValue);
        }

        public Result<U, TError> Map<U>(Func<TResult, U> mapping) where U : notnull =>
            IsOk
                ? Result<U, TError>.Ok(mapping(_resultValue))
                : Result<U, TError>.Error(_resultError);

        public Result<TResult, U> MapError<U>(Func<TError, U> mapping) where U : notnull =>
            IsOk
                ? Result<TResult, U>.Ok(_resultValue)
                : Result<TResult, U>.Error(mapping(_resultError));

        public TResult[] ToArray() =>
            IsOk ? [_resultValue] : [];

        public List<TResult> ToList() =>
            IsOk ? [_resultValue] : [];

        public Option<TResult> ToOption() =>
            IsOk ? _resultValue : Option.None<TResult>();
    }
}
