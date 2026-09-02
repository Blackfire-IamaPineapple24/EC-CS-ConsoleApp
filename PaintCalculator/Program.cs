using System;

namespace PaintCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            float length;
            float height;
            float coverage;
            float cost;

            // Ask the user to input the length and height of a wall.
            Console.Write("How long is the wall? ");
            while (!float.TryParse(Console.ReadLine(), out length))
            {
                Console.WriteLine("That is not a number.");
                Console.Write("Try again. ");
            }
            Console.Write("How tall is the wall? ");
            while (!float.TryParse(Console.ReadLine(), out height))
            {
                Console.WriteLine("That is not a number.");
                Console.Write("Try again. ");
            }

            // Ask the user for the amount and cost of paint.
            Console.Write("What is the coverage of the paint? ");
            while (!float.TryParse(Console.ReadLine(), out coverage))
            {
                Console.WriteLine("That is not a number.");
                Console.Write("Try again. ");
            }
            Console.Write("How much does the paint cost? £");
            while (!float.TryParse(Console.ReadLine(), out cost))
            {
                Console.WriteLine("That is not a number.");
                Console.Write("Try again. £");
            }

            float area = length * height;
            float paintVol = area / coverage;
            float totalCost = paintVol * cost;

            Console.WriteLine($"You will need £{totalCost.ToString("N")}'s worth of paint.");
            Console.Write("Press any button to exit.");
            Console.ReadKey();
        }
    }
}