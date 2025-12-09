using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_assignment_2_2025_75428.models
{
    public static class ExamQuestion_4
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Exam Question 4 executed.");
            SampleQuestionMethod();
            // Test Part A
            Console.WriteLine("\n=== Testing Part A: Format to 5 Digits ===");
            Console.WriteLine($"FormatToFiveDigits(42) = {FormatToFiveDigits(42)}");
            Console.WriteLine($"FormatToFiveDigits(123) = {FormatToFiveDigits(123)}");
            Console.WriteLine($"FormatToFiveDigits(99999) = {FormatToFiveDigits(99999)}");
            Console.WriteLine($"FormatToFiveDigits(7) = {FormatToFiveDigits(7)}");

            // Test Part B
            Console.WriteLine("\n=== Testing Part B: Format Price ===");
            Console.WriteLine($"FormatPrice(1234.5) = {FormatPrice(1234.5)}");
            Console.WriteLine($"FormatPrice(42) = {FormatPrice(42)}");
            Console.WriteLine($"FormatPrice(999999.99) = {FormatPrice(999999.99)}");
            Console.WriteLine($"FormatPrice(0.5) = {FormatPrice(0.5)}");
        }

        public static void SampleQuestionMethod()
        {
            
            Console.WriteLine("Testing String Formatting Methods");
        }
        public static string FormatToFiveDigits(int number)
        {
           
            return number.ToString("D5");
        }
        public static string FormatToFiveDigitsAlternative(int number)
        {
           
            return number.ToString().PadLeft(5, '0');
        }
        public static string FormatPrice(double price)
        {
            return price.ToString("C2", CultureInfo.GetCultureInfo("en-IE"));
        }
        public static string FormatPriceAlternative(double price)
        {
            
            string formatted = price.ToString("N2");

           
            return "€" + formatted;
        }
        public static string FormatPriceWithSymbol(double price, string currencySymbol = "€")
        {
            return $"{currencySymbol}{price:N2}";
        }
        public static string FormatPriceSimple(double price)
        {
            
            string withTwoDecimals = price.ToString("F2");
            if (double.TryParse(withTwoDecimals, out double parsedPrice))
            {
               
                string withSeparators = parsedPrice.ToString("N2");
                return "€" + withSeparators;
            }

            return "€0.00"; 
        }
    }
}
