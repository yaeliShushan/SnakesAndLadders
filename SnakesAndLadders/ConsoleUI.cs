using SnakesAndLadders.Models;

namespace SnakesAndLadders
{
    internal class ConsoleUI
    {
        public void InitializeGame()
        {
            Console.WriteLine("Welcome to Snakes and Ladders!");
            Console.WriteLine("1. Default game");
            Console.WriteLine("2. Custom game");

            int gameMode = ReadInt("Select game mode: ", 1, 2);

            int playerCount = 2;
            int snakeCount = 0;
            int ladderCount = 0;

            if (gameMode == 2)
            {
                int maxPairs = (Board.Size * Board.Size / 2) - 1;

                playerCount = ReadInt("Enter number of players: ", 2);

                snakeCount = ReadInt(
                    $"Enter number of snakes (0-{maxPairs}): ",
                    0, maxPairs);

                ladderCount = ReadInt(
                    $"Enter number of ladders (0-{maxPairs - snakeCount}): ",
                    0, maxPairs - snakeCount);
            }

            Player[] players = new Player[playerCount];

            Console.WriteLine("Enter the names of the players:");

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

            Game game;

            if (gameMode == 1)
            {
                game = new Game(players);
            }
            else
            {
                game = new Game(players, snakeCount, ladderCount);
            }

            PlayGame(game, playerCount);
        }

        private int ReadInt(string message, int min, int max = int.MaxValue)
        {
            Console.Write(message);

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int value)
                    && value >= min && value <= max)
                {
                    return value;
                }

                Console.Write(
                    $"Please enter a valid number between {min} and {max}: ");
            }
        }

        private void PlayGame(Game game, int playerCount)
        {
            int turnsInRound = 0;
            int roundNumber = 1;

            while (!game.IsGameOver())
            {
                Console.WriteLine(
                    $"\n{game.GetCurrentPlayerName()}'s turn. Press Enter to roll the dice.");

                Console.ReadLine();

                Game.TurnResult result = game.PlayTurn();

                Console.WriteLine(
                    $"{result.PlayerName} rolled {result.Dice1Result} and {result.Dice2Result}.");

                switch (result.SpecialFeature)
                {
                    case SpecialFeatureType.Ladder:
                        Console.WriteLine(
                            $"{result.PlayerName} climbed a ladder from square {result.LandingPosition} to square {result.FinalPosition}.");
                        break;

                    case SpecialFeatureType.Snake:
                        Console.WriteLine(
                            $"{result.PlayerName} slid down a snake from square {result.LandingPosition} to square {result.FinalPosition}.");
                        break;
                    case SpecialFeatureType.Gold:
                        if (result.LandingPosition == result.FinalPosition)
                        {
                            Console.WriteLine(
                                $"{result.PlayerName} landed on a gold square and stayed in place.");
                        }
                        else
                        {
                            Console.WriteLine(
                                $"{result.PlayerName} landed on a gold square and swapped positions with the leading player, moving from square {result.LandingPosition} to square {result.FinalPosition}.");
                        }
                        break;

                    default:
                        Console.WriteLine(
                            $"{result.PlayerName} moved from square {result.PreviousPosition} to square {result.FinalPosition}.");
                        break;
                }

                turnsInRound++;

                if (result.IsWinner)
                {
                    Console.WriteLine($"{result.PlayerName} has won the game!");
                    Console.WriteLine("Final players' positions:");

                    PrintPlayersPositions(game);
                }
                else if (turnsInRound == playerCount)
                {
                    Console.WriteLine($"\nEnd of round {roundNumber}:");

                    PrintPlayersPositions(game);

                    turnsInRound = 0;
                    roundNumber++;
                }
            }
        }

        private void PrintPlayersPositions(Game game)
        {
            foreach (var player in game.GetPlayersPositions())
            {
                Console.WriteLine($"{player.Name}: {player.Position}");
            }
        }
    }
}