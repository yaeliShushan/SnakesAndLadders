using SnakesAndLadders.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SnakesAndLadders
{
    internal class ConsoleUI
    {
        private Game game;
        private int playerCount = 2;
        


        public void InitializeGame()
        {
            Player[] players = new Player[playerCount];
            Console.WriteLine("Welcome to Snakes and Ladders!");
            Console.WriteLine("Enter the names of the players :");
            for (int i = 0; i < playerCount; i++)
            {
                Console.Write($"Player {i + 1}: ");
                string? playerName = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(playerName))
                {
                    Console.Write("Please enter a valid name: ");
                    playerName = Console.ReadLine();
                }
                players[i] = new Player(playerName);
            }
            game=new Game(players);
            PlayGame();

        }
        private void PlayGame()
        {
            while (!game.IsGameOver())
            {
                Console.WriteLine($"\n{game.GetCurrentPlayerName()}'s turn. Press Enter to roll the dice.");
                Console.ReadLine();
                Game.TurnResult result = game.PlayTurn();
                Console.WriteLine($"{result.PlayerName} rolled {result.Dice1Result} and {result.Dice2Result}.");

                switch (result.SpecialFeature)
                {
                    case SpecialFeatureType.Ladder:
                        Console.WriteLine($"{result.PlayerName} climbed a ladder from square {result.LandingPosition} to square {result.FinalPosition}.");
                        break;

                    case SpecialFeatureType.Snake:
                        Console.WriteLine($"{result.PlayerName} slid down a snake from square {result.LandingPosition} to square {result.FinalPosition}.");
                        break;

                    default:
                        Console.WriteLine($"{result.PlayerName} moved from square {result.PreviousPosition} to square {result.FinalPosition}.");
                        break;
                }
    
                if (result.IsWinner)
                {
                    Console.WriteLine($"{result.PlayerName} has won the game!");
                    //break;
                }
                Console.WriteLine("Current players' positions:");

                foreach (var player in game.GetPlayersPositions())
                {
                    Console.WriteLine($"{player.Name}: {player.Position}");
                }

            }
        }
    }
}
