// Program.cs
using System;

using System;

namespace DiceSim
{
    class Program
    {
        static void Main(string[] args)
        {

            int numRolls = ReadPositiveInt("How many dice rolls would you like? ");

            DiceRoller roller = new DiceRoller();
            int[] counts = roller.RollDice(numRolls);

            Console.WriteLine();
            Console.WriteLine("Results");
            Console.WriteLine($"Total rolls: {numRolls}");
            Console.WriteLine();

            for (int total = 2; total <= 12; total++)
            {
                double percent = (counts[total] / (double)numRolls) * 100.0;
                int stars = (int)Math.Round(percent); // each star shows 1%
                Console.Write($"{total}: ");
                Console.WriteLine(new string('*', stars));
            }
            
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value > 0)
                    return value;

                Console.WriteLine("Please enter a positive whole number.");
            }
        }
    }
}