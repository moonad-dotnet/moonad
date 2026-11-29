namespace Moonad
{
    public static class Option
    {
        public static Option<T> None<T>() where T : notnull =>
            Option<T>.None.Instance;

        public static Option<T> Some<T>(T value) where T : notnull =>
            new Option<T>.Some(value);
    }
}
