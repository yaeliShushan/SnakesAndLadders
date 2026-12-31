using System;
using System.Collections.Generic;
using System.Text;

namespace SnakesAndLadders.Models
{
    internal class Player(string name)
    {
        public string Name { get; set; } = name;
        public int Position { get; private set; } = 0;

        public void MoveTo(int newPosition)
        {
            Position = newPosition;
        }
    }
}
