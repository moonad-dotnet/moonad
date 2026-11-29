namespace Moonad.Tests.ValueOptions
{
    public class ValueOptionTV6Tests
    {
        [Fact]
        public void ValueOptionOfBoolCanBeUsedAsCondition()
        {
            ValueOption<bool> some = false;

            Assert.True(some ? true : false);
            Assert.False(ValueOption<bool>.None() ? true : false);
        }

        [Fact]
        public void MapChangesTheType()
        {
            var option = ValueOption<int>.Some(10);

            ValueOption<double> result = option.Map(i => i / 4.0);

            Assert.Equal(2.5, result.Get());
            Assert.True(ValueOption<int>.None().Map(i => i / 4.0).IsNone);
        }

        [Fact]
        public void Map2AndMap3AcceptDifferentTypes()
        {
            var number = ValueOption<int>.Some(2);
            var factor = ValueOption<double>.Some(1.5);
            var flag = ValueOption<bool>.Some(true);

            Assert.Equal(3.0, number.Map2(factor, (n, f) => n * f).Get());
            Assert.Equal(3.0, number.Map3(factor, flag, (n, f, b) => b ? n * f : 0).Get());
            Assert.True(number.Map3(factor, ValueOption<bool>.None(), (n, f, b) => n * f).IsNone);
        }

        [Fact]
        public void ExplicitConversionReturnsValue() =>
            Assert.Equal(7, (int)ValueOption<int>.Some(7));

        [Fact]
        public void EqualsObject()
        {
            object boxed = ValueOption<int>.Some(1);

            Assert.True(ValueOption<int>.Some(1).Equals(boxed));
            Assert.False(ValueOption<int>.Some(1).Equals(null));
        }
    }
}
