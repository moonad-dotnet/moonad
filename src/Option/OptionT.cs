namespace Moonad
{
    public abstract partial class Option<T> where T : notnull
    {
        public bool IsSome => this is Some;
        public bool IsNone => this is None;

        private Option() { }

        public sealed class Some(T value) : Option<T>
        {
            internal T Value { get; } = value;
        }

        public sealed class None : Option<T>
        {
            internal static readonly None Instance = new();
        }

        public static implicit operator Option<T>(T? value)
        {
            if (value is null)
                return None.Instance;

            return new Some(value);
        }

        /// <summary>
        /// Returns the value held by a <see cref="Some"/> instance.
        /// </summary>
        /// <exception cref="OptionException">When the instance is <see cref="None"/>.</exception>
        public static explicit operator T(Option<T> option) =>
            option.Get();

        public static implicit operator bool(Option<T> option) =>
            option.IsSome;

        public override string ToString()
        {
            if (this is Some some)
                return $"Some {some.Value}";

            return "None";
        }
    }
}
