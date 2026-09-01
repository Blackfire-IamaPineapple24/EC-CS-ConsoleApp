using System;

namespace NumberSquared
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number to square: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int result = number * number;
            Console.WriteLine($"The result is {result}");
            Console.ReadKey(); // Stop the program from exiting before the user can read the output
        }
    }
}