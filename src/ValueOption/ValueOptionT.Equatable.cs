using System;
using System.Collections.Generic;

namespace Moonad
{
    public readonly partial struct ValueOption<T> : IEquatable<ValueOption<T>>
    {
        public static bool operator ==(ValueOption<T> left, ValueOption<T> right) =>
            left.Equals(right);

        public static bool operator !=(ValueOption<T> left, ValueOption<T> right) =>
            !left.Equals(right);

        public bool Equals(ValueOption<T> other)
        {
            if (Value.HasValue != other.Value.HasValue)
                return false;

            return !Value.HasValue
                || EqualityComparer<T>.Default.Equals(Value.GetValueOrDefault(), other.Value.GetValueOrDefault());
        }

        public override bool Equals(object? obj) =>
            obj is ValueOption<T> other && Equals(other);

        public override int GetHashCode() =>
            Value.HasValue ? EqualityComparer<T>.Default.GetHashCode(Value.GetValueOrDefault()) : 0;
    }
}
