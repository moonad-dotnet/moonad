using System;
using System.Collections.Generic;

namespace Moonad
{
    public interface IChoice { }

    public readonly struct Choice<T>(T value) : IChoice, IEquatable<Choice<T>> where T : notnull
    {
        private readonly T Chosen = value;

        public static implicit operator T(Choice<T> choice) =>
            choice.Chosen;

        public static bool operator ==(Choice<T> left, Choice<T> right) =>
            left.Equals(right);

        public static bool operator !=(Choice<T> left, Choice<T> right) =>
            !left.Equals(right);

        public bool Equals(Choice<T> other) =>
            EqualityComparer<T>.Default.Equals(Chosen, other.Chosen);

        public override bool Equals(object? obj) =>
            obj is Choice<T> other && Equals(other);

        public override int GetHashCode() =>
            Chosen is null ? 0 : EqualityComparer<T>.Default.GetHashCode(Chosen);

        public override string ToString() =>
            Chosen?.ToString() ?? string.Empty;
    }
}
