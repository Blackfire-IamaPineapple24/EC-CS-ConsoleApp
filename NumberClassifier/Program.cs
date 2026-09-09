using System;

namespace NumberClassifier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Number Classifier";

            int num = 0;
            string posState = "negative";
            string evenState = "odd";

            Console.Write("Enter a whole number. ");
            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("That is not a valid whole number.");
                Console.Write("Try again. ");
            }

            if (num %2 == 0)
            {
                evenState = "even";
            }
            if (num >= 0)
            {
                posState = "positive";
            }

            Console.WriteLine($"{num} is a {posState}, {evenState} number.");
            Console.ReadKey();
        }
    }
}