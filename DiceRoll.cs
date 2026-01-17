// DiceRoller.cs
using System;

namespace DiceSim
{
    public class DiceRoller
    {
        public int[] RollDice(int numRolls)
        {
            int[] counts = new int[13]; 
            Random rng = new Random();

            for (int i = 0; i < numRolls; i++) //loop the loops through rolls
            {
                int die1 = rng.Next(1, 7); 
                int die2 = rng.Next(1, 7); 
                int sum = die1 + die2;
                counts[sum]++;
            }

            return counts; //returns total counts
        }
    }
}