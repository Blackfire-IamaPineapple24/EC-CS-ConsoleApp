using System;

namespace FindMin
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Find Min";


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