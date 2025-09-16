using TestPointsBet.Services;
using TestPointsBet.Services.Services;

namespace TestPointsBet.Tests
{
    public class StringFormatterComSeperator
    {
        private readonly IStringFormatter _sut;

        public StringFormatterComSeperator()
        {
            _sut = new StringFormatter();
        }

        [Fact]
        public void Test_NullItems_ReturnsEmpty()
        {
            Assert.Throws<ArgumentNullException>(() => _sut.ToCommaSeparatedList(null));
        }

        [Fact]
        public void Test_OneItem_DefaultQuote_CorrectOutPut()
        {
            var result = _sut.ToCommaSeparatedList(new[] { "apple" });
            Assert.Equal("'apple'", result);
        }
        public void Test_OneItem_DefaultQuote_IncorrectOutPut()        
        {
            var result = _sut.ToCommaSeparatedList(new[] { "apple" });
            Assert.Equal("'mac'", result);
        }

        [Fact]
        public void Test_ManyItems_DefaultQuote()
        {
            var result = _sut.ToCommaSeparatedList(new[] { "mac", "windows", "linux" });
            Assert.Equal("'mac','windows','linux'", result);
        }

        [Fact]
        public void Test_ManyItems_DefaultQuote_MixedOrder()
        {
            var result = _sut.ToCommaSeparatedList(new[] { "mac", "windows", "linux" });
            Assert.NotEqual("'windows','mac','linux'", result);
        }

        [Fact]
        public void Test_CustomQuote()
        {
            var result = _sut.ToCommaSeparatedList(new[] { "a", "b" }, "'");
            Assert.Equal("'a','b'", result);
        }

        [Fact]
        public void Test_NullQuote()
        {
            var result = _sut.ToCommaSeparatedList(new[] { "a", "b" }, quote: null!);
            Assert.Equal("a,b", result);
        }

        [Fact]
        public void Test_EmptyStringQuote()
        {
            var result = _sut.ToCommaSeparatedList(new[] { "a", "b" }, quote: "");
            Assert.Equal("a,b", result);
        }
    }
}
