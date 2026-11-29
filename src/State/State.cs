using System;

namespace Moonad
{
    /// <summary>
    /// A computation that reads and updates a state of type <typeparamref name="S"/> and produces a value of type <typeparamref name="T"/>.
    /// </summary>
    /// <remarks>
    /// Each combinator wraps the previous computation, so running a chain of N combinators uses N stack frames.
    /// Very long chains built in loops (tens of thousands of steps) may overflow the stack.
    /// </remarks>
    public sealed partial class State<S, T>(Func<S, (T, S)> f)
    {
        public Func<S, (T Value, S State)> Function { get; } = f;

        public static implicit operator State<S, T>(T value) =>
            new(s => (value, s));
    }

    public static class State
    {
        public static State<S, T> Return<S, T>(T value) =>
            new(s => (value, s));

        public static State<S, S> Get<S>() =>
            new(s => (s, s));

        public static State<S, T> Gets<S, T>(Func<S, T> f) =>
            new(s => (f(s), s));

        public static State<S, Unit> Put<S>(S newState) =>
            new(_ => (Unit.Value, newState));

        public static State<S, Unit> Modify<S>(Func<S, S> f) =>
            new(s => (Unit.Value, f(s)));

        public static State<S, T> Delay<S, T>(Func<State<S, T>> body) =>
            new(s => body().Run(s));

        public static State<S, T> Throw<S, T>(Exception ex) =>
            new(_ => throw ex);

        public static Func<T, State<S, V>> Kleisli<S, T, U, V>(Func<T, State<S, U>> f, Func<U, State<S, V>> g) =>
            t => f(t).Bind(g);

        /// <summary>
        /// Runs <paramref name="body"/> with <paramref name="resource"/> and disposes it at the end of the run.
        /// Since the same instance is disposed after the first run, the resulting state can only be run once.
        /// Use the <see cref="Using{S, T, R}(Func{R}, Func{R, State{S, T}})"/> overload for a state that can be run many times.
        /// </summary>
        public static State<S, T> Using<S, T, R>(R resource, Func<R, State<S, T>> body) where R : IDisposable =>
            new(s =>
            {
                try { return body(resource).Run(s); }
                finally { resource?.Dispose(); }
            });

        /// <summary>
        /// Creates a new resource on every run, runs <paramref name="body"/> with it and disposes it at the end of the run.
        /// </summary>
        public static State<S, T> Using<S, T, R>(Func<R> resourceFactory, Func<R, State<S, T>> body) where R : IDisposable =>
            new(s =>
            {
                var resource = resourceFactory();
                try { return body(resource).Run(s); }
                finally { resource?.Dispose(); }
            });
    }
}
