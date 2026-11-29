namespace Moonad.Tests.Performance
{
    public class AllocationTests
    {
        private static long AllocatedBy(Action action)
        {
            action();
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < 1000; i++)
                action();
            return GC.GetAllocatedBytesForCurrentThread() - before;
        }

        [Fact]
        public void OptionNoneDoesNotAllocate() =>
            Assert.Equal(0, AllocatedBy(() => Option.None<int>()));

        [Fact]
        public void OptionEqualityDoesNotAllocate()
        {
            Option<int> left = 1, right = 1;
            Assert.Equal(0, AllocatedBy(() => Assert.True(left == right && left.Contains(1))));
        }

        [Fact]
        public void ValueOptionEqualityDoesNotAllocate()
        {
            var left = ValueOption<int>.Some(1);
            var right = ValueOption<int>.Some(1);
            Assert.Equal(0, AllocatedBy(() => Assert.True(left == right && !(left != right) && left.Contains(1))));
        }

        [Fact]
        public void ResultEqualityDoesNotAllocate()
        {
            var left = Result<int, string>.Ok(1);
            var right = Result<int, string>.Ok(1);
            Assert.Equal(0, AllocatedBy(() => Assert.True(left == right && left.Contains(1) && left.GetHashCode() == right.GetHashCode())));
        }

        [Fact]
        public void ChoiceConstructionEqualityAndMatchDoNotAllocate()
        {
            Choice<int, string> right = 1;
            var ok = true;
            var allocated = AllocatedBy(() =>
            {
                Choice<int, string> left = 1;
                ok &= left == right && left.Match(i => i + 1, s => s.Length) == 2;
            });

            Assert.True(ok);
            Assert.Equal(0, allocated);
        }

        [Fact]
        public void ChoiceOfFiveDoesNotAllocate()
        {
            Choice<int, string, long, double, Guid> right = 3L;
            var ok = true;
            var allocated = AllocatedBy(() =>
            {
                Choice<int, string, long, double, Guid> left = 3L;
                ok &= left == right && (long)left == 3L;
            });

            Assert.True(ok);
            Assert.Equal(0, allocated);
        }
    }
}
