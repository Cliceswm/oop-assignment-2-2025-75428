using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_assignment_2_2025_75428.models
{
    public static class ExamQuestion_3
    {
        public static void Run()
        {
            Console.WriteLine("Exam Question 3 executed.");
            SampleQuestionMethod();

            var products = new List<(string name, List<int> Ratings)>
            {
            ("Laptop", new List<int> { 5, 4, 4, 5, 3 }),
                ("Headphones", new List<int> { 4, 3, 5 }),
                ("Keyboard", new List<int> { 5, 5, 5, 4 }),
                ("Mouse", new List<int> { 3, 3, 4 })
            };
            ProcessProductRatings(products);
        }
        public static void SampleQuestionMethod()
        {
            // Sample method implementation
            Console.WriteLine("Testing Product Rating");
        }
        public static void ProcessProductRatings(List<(string Name, List<int> Ratings)> products)
        {
            Console.WriteLine("\n=== Product Ratings Analysis ===");

            string bestProduct = "";
            double bestRating = 0;
            foreach (var product in products)
            {
                string productName = product.Name;
                List<int> ratings = product.Ratings;

                // Check if product has ratings
                if (ratings == null || ratings.Count == 0)
                {
                    Console.WriteLine($"{productName}: No ratings available");
                    continue;
                }
                // Calculate average rating
                double total = 0;
                foreach (int rating in ratings)
                {
                    total += rating;
                }
                double average = total / ratings.Count;

                // Round to one decimal place
                double roundedAverage = Math.Round(average, 1);

                // Display result
                Console.WriteLine($"{productName}: Average Rating = {roundedAverage}");

                // Check if this is the best rating
                if (bestProduct == "" || roundedAverage > bestRating)
                {
                    bestProduct = productName;
                    bestRating = roundedAverage;
                }
            }

            // Show the best product
            if (bestProduct != "")
            {
                Console.WriteLine($"\nThe top-rated product is {bestProduct} with an average rating of {bestRating}");
            }
        }
        public static double CalculateAverageRating(List<int> ratings)
        {
            if (ratings == null || ratings.Count == 0)
            {
                return -1; // -1 means no ratings
            }

            int total = 0;
            foreach (int rating in ratings)
            {
                total += rating;
            }

            double average = (double)total / ratings.Count;
            return Math.Round(average, 1);
        }
       public static (string productName, double rating) FindTopRatedProduct(List<(string Name, List<int> Ratings)> products)
        {
            string topProduct = "";
            double topRating = 0;
            bool foundOne = false;

            foreach (var product in products)
            {
                double average = CalculateAverageRating(product.Ratings);

                if (average >= 0)
                {
                    if (!foundOne || average > topRating)
                    {
                        topProduct = product.Name;
                        topRating = average;
                        foundOne = true;
                    }
                }
            }

            return (topProduct, topRating);
        }
        public static string GetRatingMessage(string productName, List<int> ratings)
        {
            if (ratings == null || ratings.Count == 0)
            {
                return $"{productName}: No ratings available";
            }

            double average = CalculateAverageRating(ratings);
            if (average >= 0)
            {
                return $"{productName}: Average Rating = {average}";
            }

            return $"{productName}: No ratings available";
        }
    }
}
