using System;
using System.Collections.Generic;

namespace Moonad
{
    public abstract partial class Option<T> : IEquatable<Option<T>>
    {
        public static bool operator ==(Option<T>? left, Option<T>? right) =>
            left is null ? right is null : left.Equals(right);

        public static bool operator !=(Option<T>? left, Option<T>? right) =>
            !(left == right);

        public override bool Equals(object? obj) =>
            obj is Option<T> other && Equals(other);

        public bool Equals(Option<T>? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            if (this is Some left && other is Some right)
                return EqualityComparer<T>.Default.Equals(left.Value, right.Value);

            return this is None && other is None;
        }

        public override int GetHashCode()
        {
            if (this is Some some)
                return EqualityComparer<T>.Default.GetHashCode(some.Value);

            return 0;
        }
    }
}
