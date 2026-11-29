using System;

namespace Moonad
{
    public static class OptionExtensions
    {
        public static Option<T> Flatten<T>(this Option<Option<T>> value) where T : notnull
        {
            if (value is Option<Option<T>>.Some some)
                return some.Value;

            return Option.None<T>();
        }

        public static Option<T> ToOption<T>(this T? value) where T : class
        {
            if (value is null)
                return Option<T>.None.Instance;

            return new Option<T>.Some(value);
        }

        public static Option<T> ToOption<T>(this T? value) where T : struct
        {
            if (value.HasValue)
                return new Option<T>.Some(value.Value);
            
            return Option<T>.None.Instance;
        }
    }
}
