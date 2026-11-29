using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

class Program
{
    const int n = 8;
    const int delayMilliseconds = 400; // Пауза между ходовете.

    static int[,] board = new int[n, n];
    static int[] dx = { 2, 2, -2, -2, 1, 1, -1, -1 };
    static int[] dy = { 1, -1, 1, -1, 2, -2, 2, -2 };

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        int x0 = 0; // Начален ред.
        int y0 = 0; // Начална колона.

        board[x0, y0] = 1;
        Console.WriteLine("Търсене на маршрут...");

        if (!FindTour(x0, y0, 1))
        {
            Console.WriteLine("Няма решение.");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("Маршрутът е намерен.");
        Console.WriteLine("Натисни Enter, за да започне анимацията.");
        Console.ReadLine();

        AnimateTour();

        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("Всички 64 полета са посетени точно веднъж.");
        Console.WriteLine("Натисни Enter за изход.");
        Console.ReadLine();
    }

    static bool FindTour(int x, int y, int step)
    {
        if (step == n * n)
        {
            return true;
        }

        List<int> moves = new List<int>();

        for (int i = 0; i < 8; i++)
        {
            if (IsValid(x + dx[i], y + dy[i]))
            {
                moves.Add(i);
            }
        }

        // Първо посещаваме полетата с най-малко продължения.
        moves.Sort((a, b) =>
        {
            int countA = CountMoves(x + dx[a], y + dy[a]);
            int countB = CountMoves(x + dx[b], y + dy[b]);
            int comparison = countA.CompareTo(countB);

            return comparison != 0 ? comparison : a.CompareTo(b);
        });

        foreach (int i in moves)
        {
            int nextX = x + dx[i];
            int nextY = y + dy[i];

            board[nextX, nextY] = step + 1;

            if (FindTour(nextX, nextY, step + 1))
            {
                return true;
            }

            board[nextX, nextY] = 0;
        }

        return false;
    }

    static bool IsValid(int x, int y)
    {
        return x >= 0 && x < n &&
               y >= 0 && y < n &&
               board[x, y] == 0;
    }

    static int CountMoves(int x, int y)
    {
        int count = 0;

        for (int i = 0; i < 8; i++)
        {
            if (IsValid(x + dx[i], y + dy[i]))
            {
                count++;
            }
        }

        return count;
    }

    static void AnimateTour()
    {
        // board съдържа целия маршрут. Показваме го постепенно.
        for (int step = 1; step <= n * n; step++)
        {
            DrawBoard(step);

            if (step < n * n)
            {
                Thread.Sleep(delayMilliseconds);
            }
        }
    }

    static void DrawBoard(int step)
    {
        Console.ResetColor();

        // В истинска конзола прерисуваме дъската на същото място.
        // При пренасочен изход отпечатваме последователни дъски.
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        Console.WriteLine("РАЗХОДКА НА КОНЯ");
        Console.WriteLine("Посетени полета: " + step + " / " + (n * n));
        Console.WriteLine("Жълто: конят | Зелено: предишни полета");
        Console.WriteLine();

        Console.Write("    ");
        for (int col = 0; col < n; col++)
        {
            Console.Write(" " + col + "  ");
        }
        Console.WriteLine();

        for (int row = 0; row < n; row++)
        {
            Console.ResetColor();
            Console.Write(row.ToString().PadLeft(2) + "  ");

            for (int col = 0; col < n; col++)
            {
                int visitNumber = board[row, col];
                bool current = visitNumber == step;
                bool visited = visitNumber > 0 && visitNumber < step;

                if (current)
                {
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write(" ♞  ");
                }
                else if (visited)
                {
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    Console.ForegroundColor = ConsoleColor.White;

                    // Номерът показва кога е посетено полето.
                    Console.Write(visitNumber.ToString().PadLeft(3) + " ");
                }
                else
                {
                    Console.BackgroundColor = (row + col) % 2 == 0
                        ? ConsoleColor.White
                        : ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write("    ");
                }
            }

            Console.ResetColor();
            Console.WriteLine();
        }

        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("Координатите са от 0 до 7: ред и колона.");
    }
}