using System;
using System.Collections.Generic;
using System.Text;

namespace SnakesAndLadders.Models
{
    internal class Player
    {
        public string Name { get; set; }
        public int Position { get; private set; } = 0;
        public Player(string name)
        {
            Name = name;
        }
        public void MoveTo(int newPosition)
        {
            Position = newPosition;
        }
    }
}
