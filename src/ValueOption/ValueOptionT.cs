namespace Moonad
{
    public readonly partial struct ValueOption<T> where T : struct
    {
        private readonly T? Value;

        public bool IsSome => Value.HasValue;
        public bool IsNone => !Value.HasValue;

        private ValueOption(T? value) =>
            Value = value;

        public static implicit operator ValueOption<T>(T? value) =>
            new(value);

        /// <summary>
        /// Returns the value held by a Some instance.
        /// </summary>
        /// <exception cref="ValueOptionException">When the instance is None.</exception>
        public static explicit operator T(ValueOption<T> option) =>
            option.Get();

        public static implicit operator bool(ValueOption<T> option) =>
            option.IsSome;

        public static ValueOption<T> Some(T value) =>
            new(value);

        public static ValueOption<T> None() =>
            default;

        public override string ToString() =>
            Value.HasValue ? $"Some {Value.GetValueOrDefault()}" : "None";
    }
}
