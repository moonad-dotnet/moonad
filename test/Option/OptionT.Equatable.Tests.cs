namespace Moonad.Tests.Options
{
    public class OptionTEquatableTests
    {
        [Theory]
        [InlineData(10, 10, true)]
        [InlineData(20, 0, false)]
        [InlineData(null, null, true)]
        [InlineData(null, 0, false)]
        public void CompareEqualsSuccessfully(int? left, int? right, bool expected)
        {
            //Act
            var leftToCompare = left.ToOption();
            var rightToCompare = right.ToOption();

            //Assert
            Assert.Equal(expected, leftToCompare == rightToCompare);
        }

        [Fact]
        public void GetHashCodeSome()
        {
            //Arrange
            var option = Option.Some(10);

            //Act
            var hash = option.GetHashCode();

            //Assert
            Assert.Equal(10.GetHashCode(), hash);
        }

        [Fact]
        public void SomeAsHashSetKey()
        {
            //Arrange
            var set = new HashSet<Option<int>> { Option.Some(10), Option.Some(10), Option.None<int>() };

            //Assert
            Assert.Equal(2, set.Count);
        }
    }
}
