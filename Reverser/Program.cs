using System;

namespace Reverser
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Reverser";

            int numAmount = GetInt("How many numbers do you want? ");

            int[] numArray = new int[numAmount];
            for (int i = 0; i < numAmount; i++)
            {
                numArray[i] = GetInt($"Enter number [{i}] ");
            }

            Console.WriteLine("The values in the array:");
            for (int i = 0; i < numAmount; i++)
            {
                Console.Write($"{numArray[i]} ");
            }

            Console.WriteLine();
            Console.WriteLine("In reverse:");
            for (int i = numAmount - 1; i >= 0; i--)
            {
                Console.Write($"{numArray[i]} ");
            }

            Console.ReadKey();
        }

        static int GetInt(string prompt)
        {
            Console.Write(prompt);

            int num = 0;
            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("That is not a whole number.");
                Console.Write(prompt);
            }

            return num;
        }
    }
}