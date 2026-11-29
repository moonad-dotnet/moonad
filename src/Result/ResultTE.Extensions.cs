namespace Moonad
{
    public static class ResultExtensions
    {
        public static ValueOption<TResult> ToValueOption<TResult, TError>(this Result<TResult, TError> value)
            where TResult : struct where TError : notnull =>
            value.IsOk
                ? ValueOption<TResult>.Some(value.ResultValue)
                : ValueOption<TResult>.None();
    }
}
