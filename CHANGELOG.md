# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [6.1.0] - 2026-11-29

### Added
- Async support for `Result<TResult, TError>`, so chains of operations that return `Task` stay fluent:
  - `BindAsync`, `MapAsync` and `MapErrorAsync` on `Result<TResult, TError>`, taking asynchronous functions.
  - `BindAsync`, `MapAsync` and `MapErrorAsync` extensions on `Task<Result<TResult, TError>>`, taking either
    synchronous or asynchronous functions.

  ```c#
  return await repository.FindAsync(id)        // Task<Result<User, Error>>
      .BindAsync(orders.CreateAsync)           // asynchronous function
      .MapAsync(order => order.Receipt);       // synchronous function
  ```

  As with `Bind`, the chain stops at the first error and the remaining functions are not called.
  All awaits use `ConfigureAwait(false)`.

## [6.0.1] - 2026-11-29

### Changed
- The implicit conversion to `Option<T>` now takes `T` instead of `T?`. Converting a nullable value still results
  in `None` at run time, but projects with nullable reference types enabled get a `CS8604` warning when passing a
  value that may be `null`. Use `ToOption()` to convert nullable values explicitly:

  ```c#
  string? name = lib.GetName();
  Option<string> option = name.ToOption();   // None when name is null, no warning
  Option<string> known = "Moonad";           // implicit conversion for values that exist
  ```

  Projects that treat warnings as errors need to switch these conversions to `ToOption()`.

## [6.0.0] - 2026-11-29

This is a major release with breaking changes. See **Migrating from 5.x** below.

### Changed (breaking)
- Conversions that can throw are now `explicit`:
  `Option<T> → T`, `ValueOption<T> → T`, `Result<TResult, TError> → TResult`, `Result<TResult, TError> → TError`,
  `Result<TError> → TError` and `Choice<…> → Tn`. As a side effect, `Option<bool>` and `ValueOption<bool>`
  can now be used as conditions (`if (option)`), which was ambiguous before.
- The implicit conversion `bool → Result<TError>` was removed. It threw for `false` and was ambiguous for `Result<bool>`.
  Use `Result<TError>.Ok()` instead.
- `Map` now follows F# semantics and takes a plain mapping function (`T → U`) instead of a binder:
  - `Option<T>.Map<TResult>(Func<T, TResult>)`. A `null` returned by the mapping results in `None`.
  - `ValueOption<T>.Map<TResult>(Func<T, TResult>)`.
  - `Result<TResult, TError>.Map<U>(Func<TResult, U>)` and `MapError<U>(Func<TError, U>)`.
  - The non-generic `Option<T>.Map/Map2/Map3` overloads were removed. Use `Bind` to chain functions that return an option or result.
- `Map2`/`Map3` accept options of different types: `Map2<T2, TResult>(Option<T2>, Func<T, T2, TResult>)`.
  `ValueOption<T>` gained `Map3`.
- `Option<T>.Filter` and `ValueOption<T>.Filter` take `Func<T, bool>` instead of a predicate over the option.
- `Result<TResult, TError>.ToArray()` returns `TResult[]` instead of `Array`.
- `State<S, T>` instance methods now operate on `this` instead of ignoring it and taking the state as a parameter:
  `Bind(binder)`, `Map(f)`, `Map2(other, f)`, `Map3(second, third, f)`, `Lift(f)`, `Lift2(other, f)`, `Zip(other)`,
  `SequenceLeft(next)`, `SequenceRight(next)`, `TryFinally(compensation)` and `TryWith(handler)`.
- Methods that did not depend on an instance moved to the new static class `State`:
  `State.Get<S>()`, `State.Gets<S, T>(f)`, `State.Put<S>(s)`, `State.Modify<S>(f)`, `State.Delay<S, T>(body)`,
  `State.Throw<S, T>(ex)`, `State.Kleisli<S, T, U, V>(f, g)` and both `State.Using` overloads. `State.Return<S, T>(value)` was added.
- `State<S, T>.Function` no longer has a private setter.
- `Choice<T1, …, Tn>.Chosen` is now a nullable property (`IChoice?`) instead of a field. Reading it allocates;
  use the new `Match` method on hot paths.
- `Option` is now a `static class`.
- `OptionException`, `ValueOptionException`, `ChoiceValueException`, `ResultValueException` and `ErrorValueException`
  now derive from `InvalidOperationException`. `ValueOptionException` is now `sealed`.

### Added
- `Choice<T1, …, Tn>.Match` with `Func` (returns a value) and `Action` overloads.
- `Choice<T1, …, Tn>.ToString()` returns the chosen value.
- `Option<T>` implements `IEquatable<Option<T>>`, and `==`/`!=` accept `null` operands.
- `Choice<T>` implements `IEquatable<Choice<T>>` with `==`/`!=`.
- `State.Return<S, T>(value)`.

### Fixed
- `Choice<T>.ToString()` no longer throws on `default` instances.
- `ValueOption<T>.Equals(object?)` has the correct nullable annotation.

### Performance
- `Choice<T1, …, Tn>` stores the chosen value in typed fields instead of boxing it into an `IChoice`.
  Construction, conversion, equality and `Match` no longer allocate (48 bytes → 0 bytes per construction and comparison).
  The struct is larger now, since it has one field per type argument.
- Equality, hashing and `Contains` use `EqualityComparer<T>.Default` in `Option<T>`, `ValueOption<T>`,
  `Result<TResult, TError>` and `Choice`, which avoids boxing value types.
- `Option<T>`, `ValueOption<T>` and `Result<TResult, TError>` methods read the stored value directly after checking the case,
  instead of going through `Get()`/`ResultValue`/`ErrorValue` again.
- `Result<TResult, TError>.Contains` compares the value directly instead of building a temporary `Result`.

### Known limitations
- `Result<T, T>` and `Choice<T, T, …>` (repeated type arguments) cannot use the implicit conversions or the
  constructors, which are ambiguous. Use `Ok`/`Error` for results.
- `(bool)option` is ambiguous for `Option<bool>`/`ValueOption<bool>`; use `Get()`.
- `State<S, T>` composes closures, so running a chain of N combinators uses N stack frames. Very long chains
  built in loops may overflow the stack.
- If your code lives in a namespace whose last segment is `State`, refer to the static class as `Moonad.State`.

### Migrating from 5.x
| 5.x | 6.0 |
|---|---|
| `int value = option;` | `int value = (int)option;` or `option.Get()` |
| `Result<E> r = true;` | `var r = Result<E>.Ok();` |
| `option.Map(x => Option.Some(f(x)))` | `option.Map(f)` or `option.Bind(x => Option.Some(f(x)))` |
| `option.Filter(o => o.Get() > 0)` | `option.Filter(x => x > 0)` |
| `result.Map(x => Result<U, E>.Ok(f(x)))` | `result.Map(f)` |
| `state.Map(f, state)` / `state.Bind(f, state)` | `state.Map(f)` / `state.Bind(f)` |
| `x.Map2(f, x, y)` / `x.Zip(x, y)` | `x.Map2(y, f)` / `x.Zip(y)` |
| `anyState.Get()` / `anyState.Put(s)` / `anyState.Modify(f)` | `State.Get<S>()` / `State.Put(s)` / `State.Modify<S>(f)` |
| `body.TryFinally(body, c)` / `body.TryWith(body, h)` | `body.TryFinally(c)` / `body.TryWith(h)` |
| `anyState.Using(r, body)` | `State.Using(r, body)` |
| `choice.Chosen is Choice<int> c` (hot path) | `choice.Match(i => …, s => …)` |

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
