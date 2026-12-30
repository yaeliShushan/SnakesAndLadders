using SnakesAndLadders.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using static SnakesAndLadders.Models.Game;

namespace SnakesAndLadders.Models
{
    internal class Game
    {
        private Board board;
        private Player[] players;
        private Dice dice1;
        private Dice dice2;
        private int currentPlayerIndex;
        private bool GameOver;
        private Game(Player[] players, Board board)
        {
            this.board = board;
            this.players = players;
            this.dice1 = new Dice();
            this.dice2 = new Dice();
            currentPlayerIndex = 0;
            GameOver = false;
        }

        public Game(Player[] players)//part A
            : this(players, new Board())
        {
        }

        public Game(Player[] players, int snakeCount, int ladderCount)
            : this(players, new Board(snakeCount, ladderCount))//part B
        {
        }
        public string GetCurrentPlayerName()
        {
            return players[currentPlayerIndex].Name;
        }
        public bool IsGameOver()
        {
            return GameOver;
        }
        internal record TurnResult(
            string PlayerName,
            int Dice1Result,
            int Dice2Result,
            int PreviousPosition,
            int LandingPosition,
            SpecialFeatureType SpecialFeature,
            int FinalPosition,
            bool IsWinner= false
);

        public TurnResult PlayTurn()
        {
            if(GameOver)
            {
                throw new InvalidOperationException("The game is over. No more turns can be played.");
            }
            string playerName = GetCurrentPlayerName();
            int dice1Result = dice1.Roll();
            int dice2Result = dice2.Roll();
            int previousPosition = players[currentPlayerIndex].Position;
            int landingPosition = previousPosition + dice1Result + dice2Result;
            int finalPosition;
            SpecialFeatureType specialFeature = SpecialFeatureType.None;
            bool isWinner = false;
            if (landingPosition > Board.Size*Board.Size)
            {
                finalPosition = Board.Size * Board.Size;
              
            }
            else
            {
                finalPosition = board.GetDestinationSquare(landingPosition);
                specialFeature = board.GetSpecialFeature(landingPosition);

            }
            if (landingPosition == finalPosition) //במקרה שמדובר בריבוע מיוחד אבל אין שינוי במיקום הסופי, כלומר נפלנו על זנב של נחש או על ראש של סולם 
            {
                specialFeature = SpecialFeatureType.None;
            }

            players[currentPlayerIndex].MoveTo(finalPosition);

            if ( finalPosition >= Board.Size*Board.Size) 
            {
                isWinner = true;
                GameOver = true;
            }
            else
            {
                currentPlayerIndex = (currentPlayerIndex + 1) % players.Length;
            }




            return new TurnResult(
                PlayerName: playerName,
                Dice1Result: dice1Result,
                Dice2Result: dice2Result,
                PreviousPosition: previousPosition,
                LandingPosition: landingPosition,
                SpecialFeature: specialFeature,
                FinalPosition: finalPosition,
                IsWinner: isWinner
            );

        }
        public (string Name, int Position)[] GetPlayersPositions()
        {
            return players
                .Select(player => (player.Name, player.Position))
                .ToArray();
        }
    }
}