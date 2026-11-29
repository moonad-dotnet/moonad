namespace Moonad
{
    public static class ValueOptionExtensions
    {
        public static ValueOption<T> Flatten<T>(this ValueOption<ValueOption<T>> value) where T : struct =>
            value.IsSome ? value.Get() : default;

        public static ValueOption<T> ToValueOption<T>(this T? value) where T : struct =>
            value;
    }
}
