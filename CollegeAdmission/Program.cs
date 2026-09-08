using System;

namespace CollegeAdmission
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "College Admission";

            int mathsMark = 0;
            int physMark = 0;
            int chemMark = 0;

            Console.Write("Enter your mark in maths: ");
            while (!int.TryParse(Console.ReadLine(), out mathsMark))
            {
                Console.WriteLine("That is not a valid number.");
                Console.Write("Try again. ");
            }
            Console.Write("Enter your mark in physics: ");
            while (!int.TryParse(Console.ReadLine(), out physMark))
            {
                Console.WriteLine("That is not a valid number.");
                Console.Write("Try again. ");
            }
            Console.Write("Enter your mark in chemistry: ");
            while (!int.TryParse(Console.ReadLine(), out chemMark))
            {
                Console.WriteLine("That is not a valid number.");
                Console.Write("Try again. ");
            }

            if (mathsMark >= 65 && physMark >= 55 && chemMark >= 50)
            {
                Console.WriteLine("You are eligible for admission into the professional course.");
            }
            else
            {
                Console.WriteLine("Sorry, you are not eligible for admission into the professional course.");
            }
        }
    }
}