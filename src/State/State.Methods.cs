using System;

namespace Moonad
{
    public sealed partial class State<S, T>
    {
        public (T, S) Run(S initial) =>
            Function(initial);

        public T Eval(S initial) =>
            Function(initial).Value;

        public S Exec(S initial) =>
            Function(initial).State;

        /// <summary>
        /// Runs <paramref name="sf"/> and then this state, applying the resulting function to this state's value.
        /// </summary>
        public State<S, U> Apply<U>(State<S, Func<T, U>> sf) =>
            new(s =>
            {
                var (f, s2) = sf.Function(s);
                var (x, s3) = Function(s2);
                return (f(x), s3);
            });

        public State<S, U> Bind<U>(Func<T, State<S, U>> binder) =>
            new(s =>
            {
                var (value, newState) = Function(s);
                return binder(value).Function(newState);
            });

        public State<S, U> Lift<U>(Func<T, U> f) =>
            Map(f);

        public State<S, V> Lift2<U, V>(State<S, U> other, Func<T, U, V> f) =>
            Map2(other, f);

        public State<S, U> Map<U>(Func<T, U> f) =>
            new(s =>
            {
                var (value, newState) = Function(s);
                return (f(value), newState);
            });

        public State<S, V> Map2<U, V>(State<S, U> other, Func<T, U, V> f) =>
            new(s =>
            {
                var (a, s2) = Function(s);
                var (b, s3) = other.Function(s2);
                return (f(a, b), s3);
            });

        public State<S, W> Map3<U, V, W>(State<S, U> second, State<S, V> third, Func<T, U, V, W> f) =>
            new(s =>
            {
                var (a, s2) = Function(s);
                var (b, s3) = second.Function(s2);
                var (c, s4) = third.Function(s3);
                return (f(a, b, c), s4);
            });

        /// <summary>Runs this state and then <paramref name="next"/>, keeping the value of <paramref name="next"/>.</summary>
        public State<S, U> SequenceRight<U>(State<S, U> next) =>
            new(s => next.Function(Function(s).State));

        /// <summary>Runs this state and then <paramref name="next"/>, keeping the value of this state.</summary>
        public State<S, T> SequenceLeft<U>(State<S, U> next) =>
            new(s =>
            {
                var (value, s2) = Function(s);
                return (value, next.Function(s2).State);
            });

        public State<S, T> TryFinally(Action compensation) =>
            new(s =>
            {
                try { return Function(s); }
                finally { compensation(); }
            });

        /// <summary>
        /// Runs this state and, if it throws, runs the state returned by <paramref name="handler"/> from the original input state.
        /// </summary>
        public State<S, T> TryWith(Func<Exception, State<S, T>> handler) =>
            new(s =>
            {
                try { return Function(s); }
                catch (Exception ex) { return handler(ex).Function(s); }
            });

        public State<S, (T, U)> Zip<U>(State<S, U> other) =>
            Map2(other, (a, b) => (a, b));
    }
}
