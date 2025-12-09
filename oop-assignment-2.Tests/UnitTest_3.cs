using oop_assignment_2_2025_75428.models;

namespace oop_assignment_2.Tests
{
    public class ExamQuestion_3Tests
    {
        private List<(string Name, List<int> Ratings)> GetSampleProducts()
        {
            return new List<(string Name, List<int> Ratings)>
            {
                ("Laptop", new List<int> { 5, 4, 4, 5, 3 }),
                ("Headphones", new List<int> { 4, 3, 5 }),
                ("Keyboard", new List<int> { 5, 5, 5, 4 }),
                ("Mouse", new List<int> { 3, 3, 4 })
            };
        }

        [Fact]
        public void CalculateAverageRating_ValidRatings_Works()
        {
            var ratings = new List<int> { 5, 4, 3 };
            double result = ExamQuestion_3.CalculateAverageRating(ratings);
            Assert.Equal(4.0, result);
        }

        [Fact]
        public void CalculateAverageRating_EmptyList_ReturnsMinusOne()
        {
            var ratings = new List<int>();
            double result = ExamQuestion_3.CalculateAverageRating(ratings);
            Assert.Equal(-1, result);
        }

        [Fact]
        public void CalculateAverageRating_Null_ReturnsMinusOne()
        {
            double result = ExamQuestion_3.CalculateAverageRating(null);
            Assert.Equal(-1, result);
        }

        [Fact]
        public void GetRatingMessage_WithRatings_ReturnsAverage()
        {
            var ratings = new List<int> { 5, 5 };
            string result = ExamQuestion_3.GetRatingMessage("Test", ratings);
            Assert.Equal("Test: Average Rating = 5.0", result);
        }

        [Fact]
        public void GetRatingMessage_NoRatings_ReturnsMessage()
        {
            var ratings = new List<int>();
            string result = ExamQuestion_3.GetRatingMessage("Test", ratings);
            Assert.Equal("Test: No ratings available", result);
        }

        [Fact]
        public void FindTopRatedProduct_SampleData_ReturnsKeyboard()
        {
            var products = GetSampleProducts();
            var (name, rating) = ExamQuestion_3.FindTopRatedProduct(products);
            Assert.Equal("Keyboard", name);
            Assert.Equal(4.8, rating);
        }

        [Fact]
        public void FindTopRatedProduct_EmptyRatings_Works()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Product1", new List<int> { 5 }),
                ("Product2", new List<int>()),
                ("Product3", new List<int> { 4, 4 })
            };

            var (name, rating) = ExamQuestion_3.FindTopRatedProduct(products);
            Assert.Equal("Product1", name);
            Assert.Equal(5.0, rating);
        }

        [Fact]
        public void FindTopRatedProduct_AllEmpty_ReturnsDefault()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Product1", new List<int>()),
                ("Product2", new List<int>())
            };

            var (name, rating) = ExamQuestion_3.FindTopRatedProduct(products);
            Assert.Equal("", name);
            Assert.Equal(0, rating);
        }

        [Fact]
        public void ProcessProductRatings_NoCrashWithNull()
        {
            var products = new List<(string Name, List<int> Ratings)>
            {
                ("Test", null)
            };

            var exception = Record.Exception(() => ExamQuestion_3.ProcessProductRatings(products));
            Assert.Null(exception);
        }
    }
}