using System;
using System.Collections.Generic;

namespace Moonad
{
    public readonly struct Result<TError> : IEquatable<Result<TError>> where TError : notnull
    {
        private readonly TError _errorValue;

        public readonly TError ErrorValue =>
            !IsOk
                ? _errorValue
                : throw new ErrorValueException();

        public readonly bool IsOk;
        public readonly bool IsError => !IsOk;

        private Result(bool isOk, TError resultError = default!) =>
            (IsOk, _errorValue) = (isOk, resultError);

        public static Result<TError> Ok() =>
            new(true);

        public static Result<TError> Error(TError error) =>
            new(false, error);

        public static implicit operator Result<TError>(TError error) =>
            Error(error);

        /// <summary>
        /// Returns the error held by an Error instance.
        /// </summary>
        /// <exception cref="ErrorValueException">When the instance is Ok.</exception>
        public static explicit operator TError(Result<TError> result) =>
            result.ErrorValue;

        public static implicit operator bool(Result<TError> result) =>
            result.IsOk;

        public static bool operator ==(Result<TError> left, Result<TError> right) =>
            left.Equals(right);

        public static bool operator !=(Result<TError> left, Result<TError> right) =>
            !left.Equals(right);

        public bool Equals(Result<TError> other)
        {
            if (IsOk != other.IsOk)
                return false;

            return IsOk || EqualityComparer<TError>.Default.Equals(_errorValue, other._errorValue);
        }

        public override bool Equals(object? obj) =>
            obj is Result<TError> other && Equals(other);

        public override int GetHashCode() =>
            IsOk
                ? 1
                : EqualityComparer<TError>.Default.GetHashCode(_errorValue);
    }
}
