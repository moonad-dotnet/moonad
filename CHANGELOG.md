# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [5.6.0] - 2026-11-29

### Added
- `State<S, T>.Using<R>(Func<R> resourceFactory, Func<R, State<S, T>> body)` overload. It creates a new
  resource on every run and disposes it at the end of that run, so the resulting state can be run many times.

### Fixed
- `State<S, T>.Using<R>(R resource, ...)` now invokes `body` only when the state runs, inside the
  `try/finally`. The resource is disposed even when `body` throws. Since the same instance is disposed
  after the first run, a state built with this overload can only be run once. Use the factory overload for reusable states.
- `Result<TResult, TError>.GetHashCode()` and `Result<TError>.GetHashCode()` no longer throw
  `NullReferenceException` on `default` instances.
- `ValueOptionExtensions.Flatten` can now be called on non-assignable expressions (e.g. `GetOption().Flatten()`).
  The parameter changed from `ref this` to `this`.

### Performance
- `ValueOption<T>` `==`, `!=` and `Equals` no longer box their operands (72 bytes → 0 bytes per comparison).
- `Option<T>.None` is now a cached singleton per `T`, so creating a `None` no longer allocates.
- `Result<TError>.GetHashCode()` returns a constant for `Ok` instead of the reflection-based `ValueType.GetHashCode()`.

### Compatibility
- `ValueOptionExtensions.Flatten` is source compatible, but its signature changed. Assemblies compiled
  against an earlier version must be recompiled, or calls to `Flatten` will fail with `MissingMethodException`.
