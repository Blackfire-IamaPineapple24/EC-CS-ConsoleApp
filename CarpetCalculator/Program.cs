using System;

namespace CarpetCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How much does the carpet cost per meter? ");
            float cost = Convert.ToSingle(Console.ReadLine());
            Console.Write("How wide is your room? ");
            float width = Convert.ToSingle(Console.ReadLine());
            Console.Write("How long is your room? ");
            float length = Convert.ToSingle(Console.ReadLine());

            float totalCost = float.Round(width * length * cost, 2);

            Console.WriteLine($"The final cost is {totalCost.ToString("N")}");
            Console.ReadKey();
        }
    }
}