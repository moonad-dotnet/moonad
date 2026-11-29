using System;
using System.Collections.Generic;

namespace Moonad
{
    public readonly partial struct Result<TResult, TError>
        : IEquatable<Result<TResult, TError>> where TResult : notnull where TError : notnull
    {
        private readonly TResult _resultValue;
        private readonly TError _resultError;

        public readonly TResult ResultValue =>
            IsOk
                ? _resultValue
                : throw new ResultValueException();

        public readonly TError ErrorValue =>
            !IsOk
                ? _resultError
                : throw new ErrorValueException();

        public readonly bool IsOk;
        public readonly bool IsError => !IsOk;

        private Result(bool isOk, TResult resultValue, TError resultError) =>
            (IsOk, _resultValue, _resultError) = (isOk, resultValue, resultError);

        public static Result<TResult, TError> Ok(TResult result) =>
            new(true, result, default!);

        public static Result<TResult, TError> Error(TError error) =>
            new(false, default!, error);

        /// <remarks>Ambiguous when <typeparamref name="TResult"/> and <typeparamref name="TError"/> are the same type; use <see cref="Ok"/> instead.</remarks>
        public static implicit operator Result<TResult, TError>(TResult result) =>
            Ok(result);

        /// <remarks>Ambiguous when <typeparamref name="TResult"/> and <typeparamref name="TError"/> are the same type; use <see cref="Error"/> instead.</remarks>
        public static implicit operator Result<TResult, TError>(TError error) =>
            Error(error);

        /// <exception cref="ResultValueException">When the instance is Error.</exception>
        public static explicit operator TResult(Result<TResult, TError> result) =>
            result.ResultValue;

        /// <exception cref="ErrorValueException">When the instance is Ok.</exception>
        public static explicit operator TError(Result<TResult, TError> result) =>
            result.ErrorValue;

        public static implicit operator bool(Result<TResult, TError> result) =>
            result.IsOk;

        public static bool operator ==(Result<TResult, TError> left, Result<TResult, TError> right) =>
            left.Equals(right);

        public static bool operator !=(Result<TResult, TError> left, Result<TResult, TError> right) =>
            !left.Equals(right);

        public bool Equals(Result<TResult, TError> other)
        {
            if (IsOk != other.IsOk)
                return false;

            return IsOk
                ? EqualityComparer<TResult>.Default.Equals(_resultValue, other._resultValue)
                : EqualityComparer<TError>.Default.Equals(_resultError, other._resultError);
        }

        public override bool Equals(object? obj) =>
            obj is Result<TResult, TError> other && Equals(other);

        public override int GetHashCode() =>
            IsOk
                ? EqualityComparer<TResult>.Default.GetHashCode(_resultValue)
                : EqualityComparer<TError>.Default.GetHashCode(_resultError);
    }
}
