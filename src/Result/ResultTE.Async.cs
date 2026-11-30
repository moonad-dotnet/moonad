using System;
using System.Threading.Tasks;

namespace Moonad
{
    public readonly partial struct Result<TResult, TError>
    {
        public Task<Result<U, TError>> BindAsync<U>(Func<TResult, Task<Result<U, TError>>> binder) where U : notnull =>
            IsOk
                ? binder(_resultValue)
                : Task.FromResult(Result<U, TError>.Error(_resultError));

        public async Task<Result<U, TError>> MapAsync<U>(Func<TResult, Task<U>> mapping) where U : notnull =>
            IsOk
                ? Result<U, TError>.Ok(await mapping(_resultValue).ConfigureAwait(false))
                : Result<U, TError>.Error(_resultError);

        public async Task<Result<TResult, U>> MapErrorAsync<U>(Func<TError, Task<U>> mapping) where U : notnull =>
            IsOk
                ? Result<TResult, U>.Ok(_resultValue)
                : Result<TResult, U>.Error(await mapping(_resultError).ConfigureAwait(false));
    }

    public static class ResultAsyncExtensions
    {
        public static async Task<Result<U, TError>> BindAsync<TResult, TError, U>(
            this Task<Result<TResult, TError>> result,
            Func<TResult, Result<U, TError>> binder)
            where TResult : notnull where TError : notnull where U : notnull =>
            (await result.ConfigureAwait(false)).Bind(binder);

        public static async Task<Result<U, TError>> BindAsync<TResult, TError, U>(
            this Task<Result<TResult, TError>> result,
            Func<TResult, Task<Result<U, TError>>> binder)
            where TResult : notnull where TError : notnull where U : notnull =>
            await (await result.ConfigureAwait(false)).BindAsync(binder).ConfigureAwait(false);

        public static async Task<Result<U, TError>> MapAsync<TResult, TError, U>(
            this Task<Result<TResult, TError>> result,
            Func<TResult, U> mapping)
            where TResult : notnull where TError : notnull where U : notnull =>
            (await result.ConfigureAwait(false)).Map(mapping);

        public static async Task<Result<U, TError>> MapAsync<TResult, TError, U>(
            this Task<Result<TResult, TError>> result,
            Func<TResult, Task<U>> mapping)
            where TResult : notnull where TError : notnull where U : notnull =>
            await (await result.ConfigureAwait(false)).MapAsync(mapping).ConfigureAwait(false);

        public static async Task<Result<TResult, U>> MapErrorAsync<TResult, TError, U>(
            this Task<Result<TResult, TError>> result,
            Func<TError, U> mapping)
            where TResult : notnull where TError : notnull where U : notnull =>
            (await result.ConfigureAwait(false)).MapError(mapping);

        public static async Task<Result<TResult, U>> MapErrorAsync<TResult, TError, U>(
            this Task<Result<TResult, TError>> result,
            Func<TError, Task<U>> mapping)
            where TResult : notnull where TError : notnull where U : notnull =>
            await (await result.ConfigureAwait(false)).MapErrorAsync(mapping).ConfigureAwait(false);
    }
}
