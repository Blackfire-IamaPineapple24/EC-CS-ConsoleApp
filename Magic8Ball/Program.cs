using System;

namespace Magic8Ball
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Magic 8 Ball";

            Random rand = new Random();

            List<string> responses =
            [
                "It is certain.",
                "It is decidedly so.",
                "Without a doubt.",
                "Yes, definitely.",
                "You may rely on it.",
                "As I see it, yes.",
                "Most likely.",
                "Outlook good.",
                "Yes.",
                "Signs point to yes.",

                "Reply hazy, try again.",
                "Ask again later.",
                "Better not tell you now.",
                "Cannot predict now.",
                "Concentrate and ask again.",

                "Don't count on it.",
                "My reply is no.",
                "My sources say no.",
                "Outlook not so good.",
                "Very doubtful"
            ];

            while (true)
            {
                Console.Write("Ask a question! ");
                Console.ReadLine();

                int res = rand.Next(0, responses.Count);
                Console.WriteLine(responses[res]);
            }
        }
    }
}