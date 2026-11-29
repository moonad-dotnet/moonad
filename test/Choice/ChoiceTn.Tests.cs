namespace Moonad.Tests.Choices
{
    public class ChoiceTnTests
    {
        [Fact]
        public void MatchCallsTheFunctionOfTheChosenType()
        {
            Choice<int, string> first = 10;
            Choice<int, string> second = "abc";

            Assert.Equal("int 10", first.Match(i => $"int {i}", s => $"string {s}"));
            Assert.Equal("string abc", second.Match(i => $"int {i}", s => $"string {s}"));
        }

        [Fact]
        public void MatchActionCallsTheActionOfTheChosenType()
        {
            Choice<int, string, bool> choice = true;
            var called = "";

            choice.Match(_ => called = "int", _ => called = "string", _ => called = "bool");

            Assert.Equal("bool", called);
        }

        [Fact]
        public void MatchOnDefaultThrowsChoiceValueException()
        {
            Choice<int, string> choice = default;

            Assert.Throws<ChoiceValueException>(() => choice.Match(i => i, s => s.Length));
        }

        [Fact]
        public void ChosenOfDefaultIsNull()
        {
            Choice<int, string> choice = default;

            Assert.Null(choice.Chosen);
        }

        [Fact]
        public void ToStringReturnsTheChosenValue()
        {
            Choice<int, string> choice = 42;

            Assert.Equal("42", choice.ToString());
            Assert.Equal(string.Empty, default(Choice<int, string>).ToString());
            Assert.Equal(string.Empty, default(Choice<string>).ToString());
        }

        [Fact]
        public void SameValueInDifferentPositionsIsNotEqual()
        {
            Choice<object, string> left = new Choice<object, string>((object)"a");
            Choice<object, string> right = "a";

            Assert.False(left == right);
        }

        [Fact]
        public void ChoiceOfThree()
        {
            Choice<int, string, bool> choice = "x";

            Assert.IsType<Choice<string>>(choice.Chosen);
            Assert.Equal("x", (string)choice);
            Assert.Throws<ChoiceValueException>(() => (int)choice);
            Assert.Equal(choice, (Choice<int, string, bool>)"x");
            Assert.Equal(choice.GetHashCode(), ((Choice<int, string, bool>)"x").GetHashCode());
            Assert.NotEqual(choice, (Choice<int, string, bool>)true);
        }

        [Fact]
        public void ChoiceOfFour()
        {
            Choice<int, string, bool, long> choice = 4L;

            Assert.IsType<Choice<long>>(choice.Chosen);
            Assert.Equal(4L, (long)choice);
            Assert.Equal("long", choice.Match(_ => "int", _ => "string", _ => "bool", _ => "long"));
            Assert.Equal(choice, (Choice<int, string, bool, long>)4L);
        }

        [Fact]
        public void ChoiceOfFive()
        {
            Choice<int, string, bool, long, double> choice = 5.5;

            Assert.IsType<Choice<double>>(choice.Chosen);
            Assert.Equal(5.5, (double)choice);
            Assert.Equal("double", choice.Match(_ => "int", _ => "string", _ => "bool", _ => "long", _ => "double"));
            Assert.Equal(choice, (Choice<int, string, bool, long, double>)5.5);
            Assert.Throws<ChoiceValueException>(() => (bool)choice);
        }

        [Fact]
        public void ChoiceValueExceptionIsInvalidOperationException() =>
            Assert.IsAssignableFrom<InvalidOperationException>(new ChoiceValueException());
    }
}
