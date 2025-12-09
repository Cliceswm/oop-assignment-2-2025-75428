using oop_assignment_2_2025_75428.models;

namespace oop_assignment_2.Tests
{
    public class ExamQuestion_2Tests
    {
        [Theory]
        [InlineData(10, 2, "5")]
        [InlineData(15, 3, "5")]
        [InlineData(0, 5, "0")]
        [InlineData(-10, 2, "-5")]
        [InlineData(7, 2, "3")]
        public void Divide_ValidNumbers_Works(int a, int b, string expected)
        {
            string result = ExamQuestion_2.Divide(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(10, 0)]
        [InlineData(0, 0)]
        [InlineData(-5, 0)]
        public void Divide_ByZero_ReturnsError(int a, int b)
        {
            string result = ExamQuestion_2.Divide(a, b);
            Assert.Equal("Cannot divide by zero.", result);
        }

        [Theory]
        [InlineData("42", "42")]
        [InlineData("-123", "-123")]
        [InlineData("0", "0")]
        public void ConvertToInt_ValidNumbers_Works(string input, string expected)
        {
            string result = ExamQuestion_2.ConvertToInt(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("12.34")]
        [InlineData("")]
        public void ConvertToInt_InvalidNumbers_ReturnsError(string input)
        {
            string result = ExamQuestion_2.ConvertToInt(input);
            Assert.Equal("Invalid number entered.", result);
        }

        [Fact]
        public void ConvertToInt_Null_ReturnsError()
        {
            string result = ExamQuestion_2.ConvertToInt(null);
            Assert.Equal("Invalid number entered.", result);
        }

        [Theory]
        [InlineData(18, "Registration successful.")]
        [InlineData(25, "Registration successful.")]
        [InlineData(65, "Registration successful.")]
        public void RegisterUser_ValidAge_Works(int age, string expected)
        {
            string result = ExamQuestion_2.RegisterUser(age);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(17, "User must be at least 18 to register.")]
        [InlineData(15, "User must be at least 18 to register.")]
        [InlineData(0, "User must be at least 18 to register.")]
        public void RegisterUser_InvalidAge_ReturnsError(int age, string expected)
        {
            string result = ExamQuestion_2.RegisterUser(age);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void RegisterUser_EdgeCases()
        {
            Assert.Equal("Registration successful.", ExamQuestion_2.RegisterUser(18));
            Assert.Equal("User must be at least 18 to register.", ExamQuestion_2.RegisterUser(17));
        }
    }
}