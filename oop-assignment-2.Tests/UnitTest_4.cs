using oop_assignment_2_2025_75428.models;

namespace oop_assignment_2.Tests
{
    public class ExamQuestion_4Tests
    {
        [Theory]
        [InlineData(42, "00042")]
        [InlineData(123, "00123")]
        [InlineData(99999, "99999")]
        [InlineData(7, "00007")]
        [InlineData(0, "00000")]
        public void FormatToFiveDigits_Works(int number, string expected)
        {
            string result = ExamQuestion_4.FormatToFiveDigits(number);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FormatToFiveDigitsAlternative_Works()
        {
            string result = ExamQuestion_4.FormatToFiveDigitsAlternative(42);
            Assert.Equal("00042", result);
        }

        [Fact]
        public void FormatPrice_ContainsCorrectFormatting()
        {
            string result = ExamQuestion_4.FormatPrice(1234.5);
            Assert.Contains("1,234.50", result);
        }

        [Fact]
        public void FormatPriceAlternative_StartsWithEuro()
        {
            string result = ExamQuestion_4.FormatPriceAlternative(1234.5);
            Assert.StartsWith("€", result);
            Assert.Contains("1,234.50", result);
        }

        [Fact]
        public void FormatPriceSimple_Works()
        {
            string result = ExamQuestion_4.FormatPriceSimple(1234.5);
            Assert.StartsWith("€", result);
            Assert.Contains("1,234.50", result);
        }

        [Theory]
        [InlineData(1234.5, "$", "$1,234.50")]
        [InlineData(42, "£", "£42.00")]
        public void FormatPriceWithSymbol_DifferentSymbols(double price, string symbol, string expected)
        {
            string result = ExamQuestion_4.FormatPriceWithSymbol(price, symbol);
            Assert.StartsWith(symbol, result);
        }
    }
}   