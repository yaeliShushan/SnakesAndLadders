using System;
using System.Collections.Generic;
using System.Text;


namespace SnakesAndLadders.Models
{
    internal class Square
    {
        //public int Column { get;  }
        //public int Row { get;  }
        public int Value { get; }
        private  Snake? Snake;
        private  Ladder? Ladder;
        private bool IsGoldSquare = false; //part C

        private int DestinationSquare;

        public Square(int row, int column, int value) 
        {
            //Row = row;
            //Column = column; 
            Value = value;
            
            DestinationSquare = value;
        }
        public virtual SpecialFeatureType GetSpecialFeature()
        {
            if (Snake != null)
                return SpecialFeatureType.Snake;
            if (Ladder != null)
                return SpecialFeatureType.Ladder;
            if(IsGoldSquare)
                return SpecialFeatureType.Gold; //part C

            return SpecialFeatureType.None;
        }

        public bool HasSpecialFeature()
        {
            return GetSpecialFeature() != SpecialFeatureType.None;
        }
        public void SetSnake(Snake snake)
        {
            if (HasSpecialFeature())
                throw new InvalidOperationException(
                    "Square already has a special feature.");

            Snake = snake;
            DestinationSquare = Snake.Tail;
        }
        public void SetLadder(Ladder ladder)
        {
            if (HasSpecialFeature())
                throw new InvalidOperationException(
                    "Square already has a special feature.");

            Ladder = ladder;
            DestinationSquare = Ladder.End;
        }
        public void SetGoldSquare() //part C
        {
            if (HasSpecialFeature())
                throw new InvalidOperationException(
                    "Square already has a special feature.");
            IsGoldSquare = true;
        }

        public int GetDestinationSquare()
        {
            return DestinationSquare;
        }


    }
}
