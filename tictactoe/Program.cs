using System;

namespace tictactoe
{
    class Program
    {
        static void Main(string[] args)
        {
            string player = NextPlayer("");
            string[] board = CreateBoard();

            while (!IsFinished(board) && !HasWinner(board))
            {
                DisplayBoard(board);
                MakeMove(player, board);
                player = NextPlayer(player);
            }

            DisplayBoard(board);
            if (HasWinner(board))
            {
                // The turn has already passed on, so the winner is the other player.
                Console.WriteLine($"\n{NextPlayer(player)} wins!");
            }
            else
            {
                Console.WriteLine("\nIt's a draw.");
            }
            Console.WriteLine("\nGood game. Thanks for playing.");
        }

        static string[] CreateBoard()
        {
            string[] board = new string[9];
            for (int i = 0; i < 9; i++)
            {
                board[i] = (i + 1).ToString();
            }
            return board;
        }

        static void DisplayBoard(string[] board)
        {
            Console.WriteLine();
            Console.WriteLine($"{board[0]}|{board[1]}|{board[2]}");
            Console.WriteLine("-+-+-");
            Console.WriteLine($"{board[3]}|{board[4]}|{board[5]}");
            Console.WriteLine("-+-+-");
            Console.WriteLine($"{board[6]}|{board[7]}|{board[8]}");
        }

        static bool HasWinner(string[] board)
        {
            int[][] lines =
            {
                new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 },
                new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 },
                new[] { 0, 4, 8 }, new[] { 2, 4, 6 }
            };

            foreach (int[] line in lines)
            {
                // An empty square holds its own number, so three equal squares belong to one player.
                if (board[line[0]] == board[line[1]] && board[line[1]] == board[line[2]])
                {
                    return true;
                }
            }
            return false;
        }

        static bool IsFinished(string[] board)
        {
            bool result = true;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] != "x" && board[i] != "o")
                {
                    result = false;
                    break;
                }
            }
            return result;
        }

        static void MakeMove(string player, string[] board)
        {
            while (true)
            {
                Console.Write($"\n{player}'s turn to choose a square (1-9): ");
                string input = Console.ReadLine();
                if (input == null)
                {
                    Environment.Exit(0);
                }

                if (!int.TryParse(input, out int square) || square < 1 || square > 9)
                {
                    Console.WriteLine("Please type a number from 1 to 9.");
                }
                else if (board[square - 1] == "x" || board[square - 1] == "o")
                {
                    Console.WriteLine("That square is taken. Choose another one.");
                }
                else
                {
                    board[square - 1] = player;
                    return;
                }
            }
        }

        static string NextPlayer(string current)
        {
            string player = "o";
            if (current == "" || current == "o")
            {
                player = "x";
            }
            return player;
        }
    }
}