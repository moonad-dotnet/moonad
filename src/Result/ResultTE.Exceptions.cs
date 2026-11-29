using System;

namespace Moonad
{
    public class ResultValueException : InvalidOperationException
    {
        public ResultValueException() : base("Instances of 'Error' does not hold result values.") { }
        public ResultValueException(string message) : base(message) { }
    }

    public class ErrorValueException : InvalidOperationException
    {
        public ErrorValueException() : base("Instances of 'Ok' does not hold error values.") { }
        public ErrorValueException(string message) : base(message) { }
    }
}
