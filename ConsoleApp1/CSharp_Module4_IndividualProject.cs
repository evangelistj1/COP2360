using System;
namespace ExceptionHandlingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            double Result;
            try
            {
                Console.WriteLine("Enter First Number");
                string s1 = Console.ReadLine();
                Console.WriteLine("Enter Second Number");
                string s2 = Console.ReadLine();

                int i1 = Convert.ToInt32(s1);
                int i2 = Convert.ToInt32(s2);

                Result = i1 / i2;
                Console.WriteLine($"Result: {Result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("ERROR: You should not divide by zero!");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("ERROR: Only enter integer numbers!");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("ERROR: You entered an integer number that's too big! Keep it less than 12 digits.");
            }
            Console.ReadKey();
        }
    }
}