using System;
using System.Collections.Generic;

class KentavrPlacement
{
    const int SIZE = 8;
    static int[,] board = new int[SIZE, SIZE];
    static List<(int, int)> placedKentavrs = new List<(int, int)>();    //A list of tuples that stores all the (row, col) positions where Kentavrs have been placed.

    static void Main()
    {
        Console.Write("Enter starting row (0-7): ");
        int startRow = int.Parse(Console.ReadLine());
        Console.Write("Enter starting col (0-7): ");
        int startCol = int.Parse(Console.ReadLine());

        PlaceKentavr(startRow, startCol);
        ShowBoard();
        ShowHeuristicMatrix();

        while (true)
        {
            var best = FindBestNextMove();
            if (best.row == -1)
                break;

            PlaceKentavr(best.row, best.col);
            Console.WriteLine($"\nPlacing Kentavr at ({best.row}, {best.col}) with heuristic score: {best.score}");
            ShowBoard();
            ShowHeuristicMatrix();
        }

        Console.WriteLine("\nFinal Kentavr positions:");
        foreach (var (r, c) in placedKentavrs)
            Console.WriteLine($"Kentavr at ({r}, {c})");
    }

    static void PlaceKentavr(int row, int col)
    {
        placedKentavrs.Add((row, col));
        board[row, col] = 1;

        // Rook moves
        for (int i = 0; i < SIZE; i++)
        {
            board[row, i] = 1;
            board[i, col] = 1;
        }

        // Knight moves
        int[] dx = { -2, -1, 1, 2, 2, 1, -1, -2 };
        int[] dy = { 1, 2, 2, 1, -1, -2, -2, -1 };

        for (int i = 0; i < 8; i++)
        {
            int newRow = row + dx[i];
            int newCol = col + dy[i];
            if (InBounds(newRow, newCol))
                board[newRow, newCol] = 1;
        }
    }

    static (int row, int col, int score) FindBestNextMove()
    {
        int maxScore = -1;
        int bestRow = -1, bestCol = -1;

        for (int row = 0; row < SIZE; row++)
        {
            for (int col = 0; col < SIZE; col++)
            {
                if (board[row, col] == 0)
                {
                    int score = SimulatePlacement(row, col);
                    if (score > maxScore)
                    {
                        maxScore = score;
                        bestRow = row;
                        bestCol = col;
                    }
                }
            }
        }

        return (bestRow, bestCol, maxScore);
    }

    static int SimulatePlacement(int row, int col)
    {
        bool[,] tempBoard = new bool[SIZE, SIZE];

        // Copy current board state
        for (int i = 0; i < SIZE; i++)
            for (int j = 0; j < SIZE; j++)
                tempBoard[i, j] = board[i, j] == 1;

        // Simulate rook (նավ) moves
        for (int i = 0; i < SIZE; i++)
        {
            tempBoard[row, i] = true;
            tempBoard[i, col] = true;
        }

        // Simulate knight (ձի) moves
        int[] dx = { -2, -1, 1, 2, 2, 1, -1, -2 };  // dx-ը և dy-ը աշխատում են միասին․
        int[] dy = { 1, 2, 2, 1, -1, -2, -2, -1 };  // ամեն (dx[i], dy[i]) զույգը ներկայացնում է ձիու շարժման հնարավոր ուղղություն ներկա (x, y) դիրքից

        tempBoard[row, col] = true;

        for (int i = 0; i < 8; i++)
        {
            int newRow = row + dx[i];
            int newCol = col + dy[i];
            if (InBounds(newRow, newCol))
                tempBoard[newRow, newCol] = true;
        }

        int count = 0;
        for (int i = 0; i < SIZE; i++)
            for (int j = 0; j < SIZE; j++)
                if (!tempBoard[i, j])
                    count++;

        return count;
    }

    static bool InBounds(int x, int y)
    {
        return x >= 0 && x < SIZE && y >= 0 && y < SIZE;    // Ստուգել՝ արդյոք կոորդինատները գտնվում են խաղատախտակի սահմաններում
    }

    static void ShowBoard()
    {
        Console.WriteLine("\nAttack Matrix (1 = occupied/attacked):");
        for (int i = 0; i < SIZE; i++)
        {
            for (int j = 0; j < SIZE; j++)
                Console.Write(board[i, j] + " ");
            Console.WriteLine();
        }
    }

    static void ShowHeuristicMatrix()
    {
        Console.WriteLine("\nHeuristic Matrix:");
        for (int row = 0; row < SIZE; row++)
        {
            for (int col = 0; col < SIZE; col++)
            {
                if (board[row, col] == 1)
                    Console.Write(" 1 ");
                else
                {
                    int score = SimulatePlacement(row, col);
                    Console.Write(score.ToString().PadLeft(2) + " ");
                }
            }
            Console.WriteLine();
        }
    }
}
