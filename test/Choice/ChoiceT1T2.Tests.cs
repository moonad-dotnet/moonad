namespace Moonad.Tests.Choices
{
    public class ChoiceT1T2Tests
    {
        [Fact]
        public void ImplictT1Conversion()
        {
            //Arrange
            var expected = 123;
            
            //Act
            Choice<int, string> choice = expected;

            //Assert
            Assert.IsType<Choice<int>>(choice.Chosen);
            Assert.True(expected == choice);
        }

        [Fact]
        public void ImplictT2Conversion()
        {
            //Arrange
            var expected = "Test";

            //Act
            Choice<int, string> choice = expected;

            //Assert
            Assert.Equal(expected, choice);
        }

        [Fact]
        public void CorrespondingChoice()
        {
            //Arrange
            var value1 = 123;
            var value2 = 456;

            Choice<int, string> choice1 = value1;
            Choice<string, int> choice2 = value2;

            //Assert
            Assert.Equal(value1, (int)choice1);
            Assert.Equal(value2, (int)choice2);
        }

        [Fact]
        public void DecidingChoice()
        {
            //Arrange
            var asInt = 1;
            var asString = "This is a Choice!";

            Choice<int, string> Choose(bool returnInt) =>
                returnInt ? asInt : asString;

            //Act
            Choice<int, string> choice1 = Choose(true);
            Choice<int, string> choice2 = Choose(false);

            //Assert
            Assert.IsType<Choice<int>>(choice1.Chosen);
            Assert.Equal(asInt, (int)choice1);
            Assert.IsType<Choice<string>>(choice2.Chosen);
            Assert.Equal(asString, choice2);
        }

        [Fact]
        public void DefaultEqualsDefault()
        {
            //Arrange
            Choice<int, string> left = default;
            Choice<int, string> right = default;

            //Assert
            Assert.True(left == right);
            Assert.Equal(left.GetHashCode(), right.GetHashCode());
        }

        [Fact]
        public void DefaultNotEqualsValue()
        {
            //Arrange
            Choice<int, string> left = default;
            Choice<int, string> right = 10;

            //Assert
            Assert.False(left == right);
            Assert.False(right == left);
        }

        [Fact]
        public void DefaultConversionThrowsChoiceValueException()
        {
            //Arrange
            Choice<int, string> choice = default;

            //Assert
            Assert.Throws<ChoiceValueException>(() => { int _ = (int)choice; });
        }

        [Fact]
        public void WrongTypeConversionThrowsChoiceValueException()
        {
            //Arrange
            Choice<int, string> choice = 10;

            //Assert
            Assert.Throws<ChoiceValueException>(() => { string _ = (string)choice; });
        }
    }
}
