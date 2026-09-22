using System;

namespace FindMin
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Find Min";

            int count = GetInt("How many numbers? ");
            int[] numbers = new int[count];

            for (int i = 0; i < count; i++)
            {
                numbers[i] = GetInt($"Enter int [{i}]: ");
            }

            Console.WriteLine($"The minimum value entered is {numbers.Min()}.");

            Console.ReadKey();
        }

        static int GetInt(string prompt)
        {
            Console.Write(prompt);

            int num = 0;

            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("Please enter an int.");
                Console.Write(prompt);
            }

            return num;
        }
    }
}