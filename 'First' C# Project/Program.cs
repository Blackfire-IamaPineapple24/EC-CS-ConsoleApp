using System;

namespace FirstConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string greeting = "Hello";

            Console.Write("What is your name? ");
            string name = Console.ReadLine();

            Console.WriteLine($"{greeting}, {name}!");

            Console.Write("Gimme a number. ");
            Int32 userInt = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(userInt + 1);
        }
    }
}