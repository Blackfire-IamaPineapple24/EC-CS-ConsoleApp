using System;

namespace GuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // Set up window
            Console.Title = "Guessing Game";
            Console.ForegroundColor = ConsoleColor.Blue;

            while (true)
            {
                Console.Write("Play? (Y/N, default: N) ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    PlayGame();
                }
                else
                {
                    Environment.Exit(0);
                }
            }
        }

        static void PlayGame()
        {
            Random random = new Random();
            int guess = 200; // Arbitrary number over 100 to prevent instant win

            int target = random.Next(0, 100);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Guess a number!");
            while (guess != target)
            {
                while (!int.TryParse(Console.ReadLine(), out guess))
                {
                    Console.WriteLine("That is not a number.");
                    Console.Write("Try again. ");
                }
                if (target < guess)
                {
                    Console.WriteLine($"The number is lower than {guess}!");
                }
                else if (target > guess)
                {
                    Console.WriteLine($"The number is higher than {guess}");
                }
            }

            Console.WriteLine("You win!");
        }
    }
}