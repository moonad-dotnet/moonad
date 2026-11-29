namespace Moonad.Tests.Results
{
    public class ResultTEV6Tests
    {
        [Fact]
        public void ExplicitConversions()
        {
            var ok = Result<int, string>.Ok(1);
            var error = Result<int, string>.Error("e");

            Assert.Equal(1, (int)ok);
            Assert.Equal("e", (string)error);
            Assert.Throws<ResultValueException>(() => (int)error);
            Assert.Throws<ErrorValueException>(() => (string)ok);
        }

        [Fact]
        public void ExceptionsAreInvalidOperationExceptions()
        {
            Assert.IsAssignableFrom<InvalidOperationException>(new ResultValueException());
            Assert.IsAssignableFrom<InvalidOperationException>(new ErrorValueException());
        }

        [Fact]
        public void ResultOfErrorExplicitConversion()
        {
            var error = Result<string>.Error("e");

            Assert.Equal("e", (string)error);
            Assert.Throws<ErrorValueException>(() => (string)Result<string>.Ok());
        }

        [Fact]
        public void ToValueOption()
        {
            Assert.Equal(ValueOption<int>.Some(3), Result<int, string>.Ok(3).ToValueOption());
            Assert.True(Result<int, string>.Error("e").ToValueOption().IsNone);
        }
    }
}
