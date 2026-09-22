using System;

namespace IntPile
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Integer Pile";

            int count = GetInt("Please enter the final integer: ");
            int total = 0;

            for (int i = 0; i < count; i++)
            {
                total += i + 1;
            }

            Console.WriteLine(total);

            Console.ReadKey();
        }

        static int GetInt(string prompt)
        {
            int num;

            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("That is not a valid integer.");
                Console.Write(prompt);
            }

            return num;
        }
    }
}