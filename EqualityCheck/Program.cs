using System;

namespace EqualityCheck
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Equality Check";

            int num1 = 0;
            int num2 = 0;

            Console.Write("Enter a whole number. ");
            while (!int.TryParse(Console.ReadLine(), out num1))
            {
                Console.WriteLine("That is not a valid number.");
                Console.Write("Try again. ");
            }

            Console.Write("Enter another whole number. ");
            while (!int.TryParse(Console.ReadLine(), out num2))
            {
                Console.WriteLine("That is not a valid number.");
                Console.Write("Try again. ");
            }

            if (num1 < num2)
            {
                Console.WriteLine($"{num2} is greater than {num1}.");
            }
            else if (num1 > num2)
            {
                Console.WriteLine($"{num1} is greater than {num2}.");
            }
            else
            {
                Console.WriteLine($"{num1} and {num2} are equal.");
            }

            Console.ReadKey();
        }
    }
}