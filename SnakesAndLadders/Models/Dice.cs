using System;
using System.Collections.Generic;
using System.Text;

namespace SnakesAndLadders.Models
{
    internal class Dice
    {
        public int Roll()
        {
            Random random = new Random();
            return random.Next(1, 7);
        }
    }
}
