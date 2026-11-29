namespace Moonad
{
    public static class ValueOptionExtensions
    {
        public static ValueOption<T> Flatten<T>(this ValueOption<ValueOption<T>> value) where T : struct
        { 
            if(value.IsNone)
                return ValueOption<T>.None();

            return value.Get();
        }
        
        public static ValueOption<T> ToValueOption<T>(this T? value) where T : struct
        {
            if (value.HasValue)
                return value.Value;

            return ValueOption<T>.None();
        }
    }
}
