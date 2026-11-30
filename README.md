# Moonad

![Version](https://img.shields.io/nuget/v/moonad?label=version&color=029632) ![Tests](https://img.shields.io/github/actions/workflow/status/moonad-dotnet/moonad/dotnet.yml?logo=github&label=tests&color=029632) ![Nuget](https://img.shields.io/nuget/dt/moonad?logo=nuget&label=downloads&color=029632) [![Buy me a coffee](https://img.shields.io/badge/-Buy%20me%20a%20coffee-B28F6B?logo=kofi&logoColor=FFFFFF&labelColor=413130&link=https%3A%2F%2Fko-fi.com%2Fmoonad_dotnet)](https://ko-fi.com/moonad_dotnet)

A simple F#'s monads port for C#.

This library contains the main F#'s monads found on FSharp.Core lib written in, and adapted for, C#. Check the docs at [Moonad.NET](https://moonad.net).

## What's New in 6.0.1

#### Changed
- The implicit conversion to `Option<T>` now takes `T` instead of `T?`. Converting a nullable value still results
  in `None` at run time, but projects with nullable reference types enabled get a `CS8604` warning when passing a
  value that may be `null`. Use `ToOption()` to convert nullable values explicitly:

  ```c#
  string? name = lib.GetName();
  Option<string> option = name.ToOption();   // None when name is null, no warning
  Option<string> known = "Moonad";           // implicit conversion for values that exist
  ```

  Projects that treat warnings as errors need to switch these conversions to `ToOption()`.

See the [CHANGELOG](https://github.com/moonad-dotnet/moonad/blob/main/CHANGELOG.md) for the full history, including the migration guide for 6.0.

## Installing
The project's package can be found on [Nuget](https://nuget.org/packages/moonad) and installed by your IDE or shell as following:

```shell
dotnet add package Moonad
```

or

```shell
PM> Install-Package Moonad
```

### A Note on Null Reference Types

Since our main goal is to protect the user from `NullReferenceException` we strongly recommend the use of [Nullable Reference Types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/nullable-reference-types) on any project which uses this lib.

## The Monads

F# offers in it's core library four monads to help you to have more flexibility when working with primitives and also potential null occurrences. So this library do the same.

### Choice
Also known as `Either` in some languages this monad offers you the possibility to choose one of two types to be hold by its instance.

**Example:**

```c#
public Choice<int, string> Choose(bool returnInt)
{
    if(returnInt)
        return 1;

    return "This is a Choice!";
}

var description = Choose(true).Match(
    number => $"A number: {number}",
    text => $"A text: {text}");
```

### Result

A type to express the final state of a given processing revealing its success of failure and optionally carrying a value or an error.

**Example 1 - Success indicator:**

```c#
public Result Send(Message message)
{
    try
    {
       ... 
       return Result.Ok();
    }
    catch(Exception exc)
    {
        ...
        return Result.Error();
    }
}
```

**Example 2 - Value and error returning:**

```c#
public Result<User, IError> Create(...)
{
    //When a guard clause is actioned
    return new EmptyUserNameError();

    //When all is valid
    return new User(...);
}
```

**Example 3 - Union types as errors (C# 15 / .NET 11):**

A union type works as `TError`, so the signature lists every possible error and the compiler warns when a `switch` over `ErrorValue` misses one of them.

```c#
public record EmailInUse(string Email);
public record IdentifierInUse(string Identifier);
public union CreateUserError(EmailInUse, IdentifierInUse);

public Result<User, CreateUserError> Create(string email, string identifier)
{
    if (users.ExistsByEmail(email))
        return new CreateUserError(new EmailInUse(email));

    if (users.ExistsByIdentifier(identifier))
        return (CreateUserError)new IdentifierInUse(identifier);

    return new User(email, identifier);
}

var result = Create(email, identifier);
var message = result.IsOk
    ? "User created."
    : result.ErrorValue switch
    {
        EmailInUse e => $"E-mail {e.Email} already in use.",
        IdentifierInUse i => $"Identifier {i.Identifier} already in use."
    };
```

> C# applies only one user-defined conversion at a time, so a union case can't become a `Result` directly. Wrap it in the union first, with `new CreateUserError(...)` or a cast.

### Option

This monad, also known as `Maybe`, has as its goal preventing the `NullReferenceException` by notifying the existence or absense of a value. Once a potentially null, or simply absent, value is converted to Option it's evaluated to a `Some` instance, which carry the value, or a `None` instance, which replaces the `null` and let the client works as `null` doesn't exists.

**Example 1 - Preventing null from a 3rd party lib:**
```c#
//lib.Method returns a string

var option = lib.Method().ToOption();
//The ToOption method will turn a null value into a None instance.

if(option.IsSome)
    Console.WriteLine($"Returned value: {option}");
if(option.IsNone)
    Console.WriteLine($"No returned value.");
```

**Example 2 - Creating an Option explicitly:**
```c#
public Option<int> ReturnWhenGreaterThanZero(int input) =>
    input > 0 ? input : Option.None<int>();
```

### ValueOption
It has the very same concept as Option but is intended to use with value types to be faster in performance critical scenarios.

**Example 1 - Preventing null from a 3rd party lib:**
```c#
//lib.Method returns a nullable int

var option = lib.Method().ToValueOption();
//The ToOption method will turn a null value into a None instance.

if(option.IsSome)
    Console.WriteLine($"Returned value: {option}");
if(option.IsNone)
    Console.WriteLine($"No returned value.");
```

**Example 2 - Creating an Option explicitly:**
```c#
public ValueOption<int> ReturnWhenGreaterThanZero(int input) =>
    input > 0 ? input : ValueOption<int>.None();
```

### State

The `State<T, S>` is a functional abstraction that encapsulates computations that depend on and modify state. It allows you to work with state in an immutable and composable way, avoiding the explicit passing of state between functions.

**Example:**

```csharp
var state = new State<int, int>(s => (s + 1, s + 2));
var mapped = state.Map(x => x * 2);
var (value, newState) = mapped.Run(3);
// value: 8 ((3 + 1) * 2)
// newState: 5 (3 + 2)
```
