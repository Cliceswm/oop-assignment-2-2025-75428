using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_assignment_2_2025_75428.models
{
    public static class ExamQuestion_2
    {
        public static void Run()
        {
            Console.WriteLine("Exam Question 2 executed.");
            SampleQuestionMethod();
        }

        public static void SampleQuestionMethod()
        {
            // Sample method implementation
            Console.WriteLine("Testing Question 2 Methods");
        }

        // ================ QUESTION 2.A: Safe Division ================
        public static string Divide(int numerator, int denominator)
        {
            try
            {
                int result = numerator / denominator;
                return result.ToString();
            }
            catch (DivideByZeroException)
            {
                return "Cannot divide by zero.";
            }
        }

        // ================ QUESTION 2.B: Safe Number Conversion ================
        public static string ConvertToInt(string input)
        {
            try
            {
                int number = int.Parse(input);
                return number.ToString();
            }
            catch (FormatException)
            {
                return "Invalid number entered.";
            }
            catch (OverflowException)
            {
                return "Invalid number entered.";
            }
        }

        // ================ QUESTION 2.C: User Registration ================
        public static string RegisterUser(int age)
        {
            try
            {
                if (age < 18)
                {
                    throw new ArgumentOutOfRangeException(nameof(age), "Age must be 18 or older");
                }

                return "Registration successful.";
            }
            catch (ArgumentOutOfRangeException)
            {
                return "User must be at least 18 to register.";
            }
        }
    }
}
