namespace Moonad.Tests.Options
{
    public class OptionTV6Tests
    {
        [Fact]
        public void OptionOfBoolCanBeUsedAsCondition()
        {
            Option<bool> some = false;
            Option<bool> none = Option.None<bool>();

            Assert.True(some ? true : false);
            Assert.False(none ? true : false);
            Assert.False(some.Get());
        }

        [Fact]
        public void MapChangesTheType()
        {
            Option<int> option = 10;

            var result = option.Map(i => $"#{i}");

            Assert.Equal("#10", result.Get());
        }

        [Fact]
        public void MapReturningNullResultsInNone()
        {
            Option<int> option = 10;

            var result = option.Map<string>(_ => null!);

            Assert.True(result.IsNone);
        }

        [Fact]
        public void Map2AndMap3AcceptDifferentTypes()
        {
            Option<int> number = 2;
            Option<string> text = "x";
            Option<bool> flag = true;

            Assert.Equal("xx", number.Map2(text, (n, t) => string.Concat(Enumerable.Repeat(t, n))).Get());
            Assert.Equal("2x True", number.Map3(text, flag, (n, t, f) => $"{n}{t} {f}").Get());
            Assert.True(number.Map2(Option.None<string>(), (n, t) => t).IsNone);
        }

        [Fact]
        public void ExplicitConversionReturnsValue()
        {
            Option<int> option = 7;

            Assert.Equal(7, (int)option);
        }

        [Fact]
        public void ImplementsIEquatable()
        {
            IEquatable<Option<int>> option = Option.Some(1);

            Assert.True(option.Equals(Option.Some(1)));
            Assert.False(option.Equals(null));
        }

        [Fact]
        public void EqualityOperatorHandlesNull()
        {
            Option<int>? nullOption = null;

            Assert.True(nullOption == null);
            Assert.False(Option.Some(1) == nullOption);
            Assert.False(nullOption == Option.None<int>());
        }

        [Fact]
        public void OptionExceptionIsInvalidOperationException() =>
            Assert.Throws<OptionException>(() => Option.None<int>().Get()).GetType().IsSubclassOf(typeof(InvalidOperationException));
    }
}
