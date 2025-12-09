using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace oop_assignment_2_2025_75428.models
{
    public static class ExamQuestion_1
    {
        public static void Run()
        {
            Console.WriteLine("Exam Question 1 executed.");
            SampleQuestionAMethod();
            SampleQuestionBMethod();
            Console.WriteLine(GetDiscountPercentage("Bronze"));
        }



        public static void SampleQuestionAMethod()
        {
            // Sample method implementation
            Console.WriteLine("Testing Irish Mobile number (Part A)");
            Console.WriteLine("Valid numbers (should return true):");
            Console.WriteLine($"0831234567: {IsValidIrishMobileNumber("0831234567")}");
            Console.WriteLine($"0859876543: {IsValidIrishMobileNumber("0859876543")}");
            Console.WriteLine($"0891122334: {IsValidIrishMobileNumber("0891122334")}");
            Console.WriteLine($"0899988776: {IsValidIrishMobileNumber("0899988776")}");

            Console.WriteLine("\nInvalid numbers (should return false):");
            Console.WriteLine($"0812345678: {IsValidIrishMobileNumber("0812345678")}");
            Console.WriteLine($"083 1234567: {IsValidIrishMobileNumber("083 1234567")}");
            Console.WriteLine($"08312345678: {IsValidIrishMobileNumber("08312345678")}");
        }
        public static bool IsValidIrishMobileNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;
            string pattern = @"^(083|085|089)\d{7}$";
            return Regex.IsMatch(phoneNumber, pattern);
        }

        public static void SampleQuestionBMethod()
        {
            // Sample method implementation
            Console.WriteLine("Testing Discount Calculation (Part B)");

            string[] membershipLevels = { "Bronze", "Silver", "Gold", "Platinum", "Diamond", "Elite", "VIP", "Unknown", "" };

            foreach (string level in membershipLevels)
            {
                int discount = GetDiscountPercentage(level);
                Console.WriteLine($"Membership Level: '{level}' -> Discount: {discount}%");
            }
        }
        public static int GetDiscountPercentage(string level)
        {
            if (string.IsNullOrWhiteSpace(level))
                return 0;
           level = level.Trim();
            return level switch
            {
                "Bronze" => 1,
                "Silver" => 5,
                "Gold" => 10,
                "Platinum" => 15,
                "Diamond" => 20,
                "Elite" => 25,
                "VIP" => 30,
                _ => 0 // Default for unknown levels
            };
        }
        public static int GetDiscountPercentageAlternative(string level)
        {
            if (string.IsNullOrWhiteSpace(level))
                return 0;

            // Dictionary for discount lookup
            var discountRates = new Dictionary<string, int>
            {
                { "Bronze", 1 },
                { "Silver", 5 },
                { "Gold", 10 },
                { "Platinum", 15 },
                { "Diamond", 20 },
                { "Elite", 25 },
                { "VIP", 30 }
            };

            return discountRates.TryGetValue(level.Trim(), out int discount) ? discount : 0;
        }
        public static int GetDiscountPercentage_Original(string level)
        {
            if (level == "Bronze")
            {
                return 1;
            }
            else
            {
                if (level == "Silver")
                {
                    return 5;
                }
                else
                {
                    if (level == "Gold")
                    {
                        return 10;
                    }
                    else
                    {
                        if (level == "Platinum")
                        {
                            return 15;
                        }
                        else
                        {
                            if (level == "Diamond")
                            {
                                return 20;
                            }
                            else
                            {
                                if (level == "Elite")
                                {
                                    return 25;
                                }
                                else
                                {
                                    if (level == "VIP")
                                    {
                                        return 30;
                                    }
                                    else
                                    {
                                        return 0; // Unknown level
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

    }
}
