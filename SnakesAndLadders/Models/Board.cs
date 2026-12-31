using System;
using System.Collections.Generic;
using System.Text;
using static SnakesAndLadders.Models.Game;

namespace SnakesAndLadders.Models
{
    internal class Board
    {
        public const int Size = 10;
        private Square[,] GameBoard { get; }

        public Board()
        {
            GameBoard = CreateGameBoard();  
            InitializeSnakesAndLadders();
        }
        public Board(int snakeCount, int ladderCount) //part B
        {
            GameBoard = CreateGameBoard();
            InitializeRandomSnakesAndLadders(snakeCount, ladderCount);
        }

        private Square[,] CreateGameBoard()//part B
        {
            Square[,] board = new Square[Size, Size];
            int value = 1;
            // Row 0 represents the bottom row of the board.
            for (int i = 0; i < Size; i++)
            {
                if (i % 2 == 0)
                {
                    for (int j = 0; j < Size; j++)
                    {
                        board[i, j] = new Square( value++);
                    }
                }
                else
                {
                    for (int j = Size - 1; j >= 0; j--)
                    {
                        board[i, j] = new Square( value++);
                    }
                }

            }
            return board;
        }
        private (int Row, int Column) GetLocation(int value)
        {
            if (value < 1 || value > Size * Size)
                throw new ArgumentOutOfRangeException(nameof(value));

            int row = (value - 1) / Size;
            int column = (value - 1) % Size;

            if (row % 2 != 0)
                column = Size - 1 - column;

            return (row, column);
        }

        private void InitializeSnake(int head, int tail)
        {
            if (head <= tail)
                throw new ArgumentException("Snake's head must be greater than its tail.");
            var (headRow, headColumn) = GetLocation(head);
            var (tailRow, tailColumn) = GetLocation(tail);
            if (headRow <= tailRow)
                throw new ArgumentException("Snake's head must be above its tail.");
            if (GameBoard[headRow, headColumn].HasSpecialFeature() || GameBoard[tailRow, tailColumn].HasSpecialFeature())
                throw new InvalidOperationException("One of the squares already has a special feature.");
            var snake = new Snake(head, tail);
            GameBoard[headRow, headColumn].SetSnake(snake);
            GameBoard[tailRow, tailColumn].SetSnake(snake);
        }
        private void InitializeLadder(int start, int end)
        {
            if (start >= end)
                throw new ArgumentException("Ladder's start must be less than its end.");
            var (startRow, startColumn) = GetLocation(start);
            var (endRow, endColumn) = GetLocation(end);
            if (startRow >= endRow)
                throw new ArgumentException("Ladder's start must be below its end.");
            if (GameBoard[startRow, startColumn].HasSpecialFeature() || GameBoard[endRow, endColumn].HasSpecialFeature())
                throw new InvalidOperationException("One of the squares already has a special feature.");
            var ladder = new Ladder(start, end);
            GameBoard[startRow, startColumn].SetLadder(ladder);
            GameBoard[endRow, endColumn].SetLadder(ladder);
        }
        private void InitializeGoldSquare(int position) //part C
        {
            var (row, column) = GetLocation(position);
            if (GameBoard[row, column].HasSpecialFeature())
                throw new InvalidOperationException("The square already has a special feature.");
            GameBoard[row, column].SetGoldSquare();
        }   

        private void InitializeSnakesAndLadders() //part A
        {
            InitializeSnake(97, 78);
            InitializeSnake(95, 56);
            InitializeSnake(88, 6);
            InitializeSnake(62, 23);
            InitializeSnake(48, 26);
            InitializeSnake(36, 5);
            InitializeSnake(32, 10);

            InitializeLadder(80, 99);
            InitializeLadder(89, 92);
            InitializeLadder(50, 67);
            InitializeLadder(28, 76);
            InitializeLadder(21, 42);
            InitializeLadder(1, 22);
            InitializeLadder(4, 14);
            InitializeLadder(8, 30);
        }
        public int GetDestinationSquare(int value)
        {
            if (value < 1 || value > Size * Size)
                throw new ArgumentOutOfRangeException(nameof(value));
            var (row, column) = GetLocation(value);
            return GameBoard[row, column].GetDestinationSquare();
        }
        public SpecialFeatureType GetSpecialFeature(int position)
        {
            if (position < 1 || position > Size * Size)
                throw new ArgumentOutOfRangeException(nameof(position));
            var (row, column) = GetLocation(position);
            return GameBoard[row, column].GetSpecialFeature();
        }
        private List<(int First, int Second)> GenerateRandomPairs(int pairCount)
        {
            Random random = new Random();
            List<(int First, int Second)> pairs = new List<(int First, int Second)>();

            // Group available squares by board row.
            List<List<int>> values = new List<List<int>>();
            for (int i = 0; i < Size; i++)
            {
                values.Add(new List<int>());
                for (int j = 0; j < Size; j++)
                {
                    values[i].Add(GameBoard[i, j].Value);
                }
            }

            for (int i = 0; i < pairCount; i++)
            {
                // Prioritize the two largest rows to preserve enough
                // available squares in distinct rows for future pairs.
                values = values
                            .OrderByDescending(row => row.Count)
                            .ThenBy(row => random.Next()) // Randomize ties.
                            .ToList();

                // Select one random square from each of the two distinct rows.
                int randomValue1 = values[0][random.Next(values[0].Count)];
                int randomValue2 = values[1][random.Next(values[1].Count)];

                // Remove selected squares to prevent overlapping special features.
                values[0].Remove(randomValue1);
                values[1].Remove(randomValue2);

                pairs.Add((randomValue1, randomValue2));
            }

            return pairs;
        }

        private void InitializeRandomSnakesAndLadders(int snakeCount, int ladderCount)//part B
        {
           
            if (snakeCount + ladderCount > (Size * Size / 2) -1)
                throw new ArgumentException("Too many snakes and ladders for the board size.");
            if(snakeCount < 0 || ladderCount < 0)
                throw new ArgumentException("Snake and ladder counts must be non-negative.");

            var pairs = GenerateRandomPairs(snakeCount + ladderCount + 1);
            InitializeGoldSquare(pairs[0].First); //part C
            InitializeGoldSquare(pairs[0].Second); //part C

            int i = 1;
            for (; i < snakeCount; i++)
            {
                int head = Math.Max(pairs[i].First, pairs[i].Second);
                int tail = Math.Min(pairs[i].First, pairs[i].Second);
                InitializeSnake(head, tail);  
            }
            for (; i < snakeCount + ladderCount; i++)
            {
                int start = Math.Min(pairs[i].First, pairs[i].Second);
                int end = Math.Max(pairs[i].First, pairs[i].Second);
                InitializeLadder(start, end);
            }
        }

    }
}
