using oop_assignment_2_2025_75428.models;

namespace oop_assignment_2.Tests
{
    public class UnitTestQuestion_1
    {
        [Fact]
        public void IsValidIrishMobileNumber_ValidNumbers_ReturnsTrue()
        {
            Assert.True(ExamQuestion_1.IsValidIrishMobileNumber("0831234567"));
            Assert.True(ExamQuestion_1.IsValidIrishMobileNumber("0899988776"));

            Assert.True(ExamQuestion_1.IsValidIrishMobileNumber("0859876543"));
            Assert.True(ExamQuestion_1.IsValidIrishMobileNumber("0891122334"));
        }
        [Fact]
        public void IsValidIrishMobileNumber_InvalidNumbers_ReturnsFalse()
        {
            Assert.False(ExamQuestion_1.IsValidIrishMobileNumber("0812345678")); // Wrong prefix
            Assert.False(ExamQuestion_1.IsValidIrishMobileNumber("083 1234567")); // Contains space
            Assert.False(ExamQuestion_1.IsValidIrishMobileNumber("08312345678")); // Too long (11 digits)

            // Additional test cases
            Assert.False(ExamQuestion_1.IsValidIrishMobileNumber("083123456")); // Too short (9 digits)
            Assert.False(ExamQuestion_1.IsValidIrishMobileNumber("083-123-4567")); // Contains dashes
            Assert.False(ExamQuestion_1.IsValidIrishMobileNumber("abc1234567")); // Contains letters
            Assert.False(ExamQuestion_1.IsValidIrishMobileNumber("")); // Empty string
            Assert.False(ExamQuestion_1.IsValidIrishMobileNumber(null)); // Null
        }
        [Theory]
        [InlineData("0831234567", true)]
        [InlineData("0859876543", true)]
        [InlineData("0891122334", true)]
        [InlineData("0899988776", true)]
        [InlineData("0812345678", false)]
        [InlineData("083 1234567", false)]
        [InlineData("08312345678", false)]
        public void IsValidIrishMobileNumber_TheoryTest(string phoneNumber, bool expected)
        {
            bool result = ExamQuestion_1.IsValidIrishMobileNumber(phoneNumber);
            Assert.Equal(expected, result);
        }
        [Theory]
        [InlineData("Bronze", 1)]
        [InlineData("Silver", 5)]
        [InlineData("Gold", 10)]
        [InlineData("Platinum", 15)]
        [InlineData("Diamond", 20)]
        [InlineData("Elite", 25)]
        [InlineData("VIP", 30)]
        public void GetDiscountPercentage_ValidMembershipLevels_ReturnsCorrectDiscount(string level, int expectedDiscount)
        {
            int result = ExamQuestion_1.GetDiscountPercentage(level);
            Assert.Equal(expectedDiscount, result);
        }
        [Theory]
        [InlineData("")]
        [InlineData("unknown")]
        [InlineData("bronze")] // Lowercase
        [InlineData("BRONZE")] // Uppercase
        [InlineData(" Silver ")] // With spaces
        [InlineData("123")]
        public void GetDiscountPercentage_InvalidOrUnknownLevels_ReturnsZero(string level)
        {
            int result = ExamQuestion_1.GetDiscountPercentage(level);
            Assert.Equal(0, result);
        }
        [Fact]
        public void GetDiscountPercentage_NullInput_ReturnsZero()
        {
            int result = ExamQuestion_1.GetDiscountPercentage(null);
            Assert.Equal(0, result);
        }
        [Theory]
        [InlineData("Bronze", 1)]
        [InlineData("Silver", 5)]
        [InlineData("Gold", 10)]
        public void GetDiscountPercentage_WithSpaces_TrimsAndReturnsCorrectDiscount(string level, int expectedDiscount)
        {
            Assert.Equal(expectedDiscount, ExamQuestion_1.GetDiscountPercentage(" " + level + " "));
            Assert.Equal(expectedDiscount, ExamQuestion_1.GetDiscountPercentage(level + "  "));
            Assert.Equal(expectedDiscount, ExamQuestion_1.GetDiscountPercentage("  " + level));
        }
        [Fact]
        public void GetDiscountPercentageAlternative_ReturnsSameResults()
        {
            string[] testLevels = { "Bronze", "Silver", "Gold", "Platinum", "Diamond", "Elite", "VIP", "Unknown", "" };

            foreach (string level in testLevels)
            {
                int result1 = ExamQuestion_1.GetDiscountPercentage(level);
                int result2 = ExamQuestion_1.GetDiscountPercentageAlternative(level);

                Assert.Equal(result1, result2);
            }
        }
    }
}