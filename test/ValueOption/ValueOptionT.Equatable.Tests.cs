namespace Moonad.Tests.ValueOptions
{
    public class ValueOptionTEquatableTests
    {
        [Theory]
        [InlineData(10, 10, true)]
        [InlineData(20, 0, false)]
        [InlineData(null, null, true)]
        [InlineData(null, 0, false)]
        public void CompareEqualsSuccessfully(int? left, int? right, bool expected)
        {
            //Act
            var leftToCompare = left.ToValueOption();
            var rightToCompare = right.ToValueOption();

            //Assert
            Assert.Equal(expected, leftToCompare == rightToCompare);
        }


        [Fact]
        public void EqualityOperatorsDoNotAllocate()
        {
            // Arrange
            var left = ValueOption<int>.Some(1);
            var right = ValueOption<int>.Some(1);
            var result = left == right && !(left != right);

            // Act
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < 1000; i++)
                result &= left == right && !(left != right);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            // Assert
            Assert.True(result);
            Assert.Equal(0, allocated);
        }
    }
}
