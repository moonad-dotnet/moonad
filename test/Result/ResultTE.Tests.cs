namespace Moonad.Tests.Results
{
    public class ResultTETests
    {
        [Fact]
        public void IsOk()
        {
            //Arrange
            int expected = 1;

            //Act
            Result<int, string> result = expected;

            Assert.True(result);
            Assert.Equal(expected, result.ResultValue);
            Assert.Throws<ErrorValueException>(() => result.ErrorValue);
        }

        [Fact]
        public void IsError()
        {
            //Arrange
            string expected = "Error";

            //Act
            Result<int, string> result = expected;

            Assert.False(result);
            Assert.Equal(expected, result);
            Assert.Throws<ResultValueException>(() => result.ResultValue);
        }


        [Fact]
        public void GetHashCodeOfDefaultDoesNotThrow()
        {
            // Arrange
            var result = default(Result<int, string>);

            // Act
            var exception = Record.Exception(() => result.GetHashCode());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void EqualResultsHaveEqualHashCodes()
        {
            Assert.Equal(Result<int, string>.Ok(1).GetHashCode(), Result<int, string>.Ok(1).GetHashCode());
            Assert.Equal(Result<int, string>.Error("e").GetHashCode(), Result<int, string>.Error("e").GetHashCode());
        }
    }
}
