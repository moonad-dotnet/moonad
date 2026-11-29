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
            if (IsNone && other.IsNone)
                return true;

            if (IsSome && other.IsSome)
                return EqualityComparer<T>.Default.Equals(Value.GetValueOrDefault(), other.Value.GetValueOrDefault());

            return false;
        }

        public override bool Equals(object obj)
        {
            if(obj is null || obj is not ValueOption<T> other)
                return false;

            return Equals(other);
        }

        public override int GetHashCode()
        {
            if (IsSome)
                return Value.GetHashCode();

            return 0;
        }
    }
}
