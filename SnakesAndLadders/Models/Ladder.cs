using System;
using System.Collections.Generic;
using System.Text;

namespace SnakesAndLadders.Models
{
    internal class Ladder(int start, int end)
    {
        public int End { get; } = end;
        public int Start { get; } = start;


    }
}
