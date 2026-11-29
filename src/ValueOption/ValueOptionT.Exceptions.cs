using System;

namespace Moonad
{
    public readonly partial struct ValueOption<T>
    {
        internal static ValueOptionException NoneValueException() =>
            new("This instance has no value.");
    }

    public sealed class ValueOptionException(string message) : InvalidOperationException(message) { }
}
