using System;

namespace Moonad
{
    public sealed class ChoiceValueException : InvalidOperationException
    {
        public ChoiceValueException() : base("Choice value unavailable. Please check another choice.") { }
    }
}
