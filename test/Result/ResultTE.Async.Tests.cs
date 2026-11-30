namespace Moonad.Tests.Results
{
    public class ResultTEAsyncTests
    {
        private static Task<Result<int, string>> OkAsync(int value) =>
            Task.FromResult(Result<int, string>.Ok(value));

        private static Task<Result<int, string>> ErrorAsync(string error) =>
            Task.FromResult(Result<int, string>.Error(error));

        private static async Task<Result<string, string>> DescribeAsync(int value)
        {
            await Task.Yield();
            return Result<string, string>.Ok($"#{value}");
        }

        private static Result<string, string> Describe(int value) =>
            Result<string, string>.Ok($"#{value}");

        [Fact]
        public async Task BindAsyncOnOkCallsBinder()
        {
            var result = await Result<int, string>.Ok(1).BindAsync(DescribeAsync);

            Assert.Equal("#1", result.ResultValue);
        }

        [Fact]
        public async Task BindAsyncOnErrorSkipsBinder()
        {
            var called = false;

            var result = await Result<int, string>.Error("e").BindAsync(v =>
            {
                called = true;
                return DescribeAsync(v);
            });

            Assert.False(called);
            Assert.Equal("e", result.ErrorValue);
        }

        [Fact]
        public async Task MapAsyncOnOkMapsValue()
        {
            var result = await Result<int, string>.Ok(2).MapAsync(async v =>
            {
                await Task.Yield();
                return v * 10;
            });

            Assert.Equal(20, result.ResultValue);
        }

        [Fact]
        public async Task MapAsyncOnErrorKeepsError()
        {
            var result = await Result<int, string>.Error("e").MapAsync(v => Task.FromResult(v * 10));

            Assert.Equal("e", result.ErrorValue);
        }

        [Fact]
        public async Task MapErrorAsyncOnErrorMapsError()
        {
            var result = await Result<int, string>.Error("abc").MapErrorAsync(async e =>
            {
                await Task.Yield();
                return e.Length;
            });

            Assert.Equal(3, result.ErrorValue);
        }

        [Fact]
        public async Task MapErrorAsyncOnOkKeepsValue()
        {
            var result = await Result<int, string>.Ok(5).MapErrorAsync(e => Task.FromResult(e.Length));

            Assert.Equal(5, result.ResultValue);
        }

        [Fact]
        public async Task TaskBindAsyncWithSyncAndAsyncBinders()
        {
            Assert.Equal("#1", (await OkAsync(1).BindAsync(Describe)).ResultValue);
            Assert.Equal("#2", (await OkAsync(2).BindAsync(DescribeAsync)).ResultValue);
            Assert.Equal("e", (await ErrorAsync("e").BindAsync(DescribeAsync)).ErrorValue);
        }

        [Fact]
        public async Task TaskMapAsyncWithSyncAndAsyncMappings()
        {
            Assert.Equal(2, (await OkAsync(1).MapAsync(v => v + 1)).ResultValue);
            Assert.Equal(3, (await OkAsync(1).MapAsync(async v => { await Task.Yield(); return v + 2; })).ResultValue);
            Assert.Equal("e", (await ErrorAsync("e").MapAsync(v => v + 1)).ErrorValue);
        }

        [Fact]
        public async Task TaskMapErrorAsyncWithSyncAndAsyncMappings()
        {
            Assert.Equal("E", (await ErrorAsync("e").MapErrorAsync(e => e.ToUpper())).ErrorValue);
            Assert.Equal(1, (await ErrorAsync("e").MapErrorAsync(async e => { await Task.Yield(); return e.Length; })).ErrorValue);
            Assert.Equal(7, (await OkAsync(7).MapErrorAsync(e => e.Length)).ResultValue);
        }

        [Fact]
        public async Task ChainStopsAtFirstError()
        {
            var calls = 0;

            var result = await ErrorAsync("not found")
                .BindAsync(v => { calls++; return DescribeAsync(v); })
                .MapAsync(s => { calls++; return s.Length; });

            Assert.Equal(0, calls);
            Assert.Equal("not found", result.ErrorValue);
        }

        [Fact]
        public async Task ChainRunsEveryStepOnSuccess()
        {
            var result = await OkAsync(4)
                .BindAsync(DescribeAsync)
                .MapAsync(s => s.Length)
                .MapErrorAsync(e => e.Length);

            Assert.Equal(2, result.ResultValue);
        }
    }
}
