using System;
using System.Collections.Generic;
using System.Text;

namespace SnakesAndLadders.Models
{
    internal class Snake(int head, int tail)
    {
        public int Head { get; } = head;
        public int Tail { get; } = tail;
    }
}
