using Xunit;

namespace PointsBet_Backend_Online_Code_Test
{
    public class StringFormatterTests
    {
        [Fact]
        public void SingleItem_ReturnsQuotedItem()
        {
            var result = StringFormatter.ToCommaSeparatedList(new[] { "apple" }, "'");

            Assert.Equal("'apple'", result);
        }

        [Fact]
        public void MultipleItems_ReturnsCommaSeparatedQuotedItems()
        {
            var result = StringFormatter.ToCommaSeparatedList(new[] { "apple", "banana", "cherry" }, "'");

            Assert.Equal("'apple', 'banana', 'cherry'", result);
        }

        [Fact]
        public void DoubleQuote_WrapsItemsInDoubleQuotes()
        {
            var result = StringFormatter.ToCommaSeparatedList(new[] { "a", "b" }, "\"");

            Assert.Equal("\"a\", \"b\"", result);
        }

        [Fact]
        public void EmptyQuote_ReturnsItemsWithoutQuotes()
        {
            var result = StringFormatter.ToCommaSeparatedList(new[] { "x", "y" }, "");

            Assert.Equal("x, y", result);
        }

        [Fact]
        public void NullArray_ReturnsEmptyString()
        {
            var result = StringFormatter.ToCommaSeparatedList(null, "'");

            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void EmptyArray_ReturnsEmptyString()
        {
            var result = StringFormatter.ToCommaSeparatedList(new string[0], "'");

            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void ItemWithSpaces_PreservesSpaces()
        {
            var result = StringFormatter.ToCommaSeparatedList(new[] { "hello world" }, "'");

            Assert.Equal("'hello world'", result);
        }

        [Fact]
        public void MultiCharQuote_WrapsWithFullQuoteString()
        {
            var result = StringFormatter.ToCommaSeparatedList(new[] { "a", "b" }, "**");

            Assert.Equal("**a**, **b**", result);
        }
    }
}