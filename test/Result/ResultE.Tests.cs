namespace Moonad.Tests.Results
{
    public class ResultETests
    {
        [Fact]
        public void IsOk()
        {
            //Act
            var result = Result<string>.Ok();

            //Assert
            Assert.True(result);
            Assert.Throws<ErrorValueException>(() => result.ErrorValue);
        }

        [Fact]
        public void ImplicitOk()
        {
            //Act
            Result<IError> result = true;

            //Assert
            Assert.True(result);
            Assert.True(result.IsOk);
        }

        [Fact]
        public void IsError()
        {
            //Act
            Result<IError> result = new DummyError();

            //Assert
            Assert.False(result);
            Assert.IsType<DummyError>(result.ErrorValue);
        }

        [Fact]
        public void ImplicitError()
        {
            //Arrange
            static void action() { Result<IError> result = false; }

            //Assert
            Assert.Throws<ErrorValueException>(action);
        }

        [Fact]
        public void EqualErrorsAreEqual()
        {
            //Arrange
            var left = Result<string>.Error("failure");
            var right = Result<string>.Error("failure");

            //Assert
            Assert.True(left == right);
            Assert.True(left.Equals(right));
            Assert.Equal(left.GetHashCode(), right.GetHashCode());
        }

        [Fact]
        public void DifferentErrorsAreNotEqual()
        {
            //Arrange
            var left = Result<string>.Error("failure");
            var right = Result<string>.Error("other failure");

            //Assert
            Assert.False(left == right);
        }

        [Fact]
        public void OkAndErrorAreNotEqual()
        {
            //Arrange
            var left = Result<string>.Ok();
            var right = Result<string>.Error("failure");

            //Assert
            Assert.False(left == right);
        }

        [Fact]
        public void GetHashCodeOfDefaultDoesNotThrow()
        {
            // Arrange
            var result = default(Result<string>);

            // Act
            var exception = Record.Exception(() => result.GetHashCode());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void OkResultsHaveEqualHashCodes()
        {
            Assert.Equal(Result<string>.Ok().GetHashCode(), Result<string>.Ok().GetHashCode());
        }
    }

    public interface IError { }
    public readonly struct DummyError : IError { }
}
