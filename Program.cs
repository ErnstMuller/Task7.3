using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("Шахматы - вариант 22: Ферзь и король");

        Console.Write("Введите позицию белой фигуры (ферзь): ");
        string whitePos = Console.ReadLine();
        Console.Write("Введите позицию черной фигуры (король): ");
        string blackPos = Console.ReadLine();
        Console.Write("Введите позицию предполагаемого хода: ");
        string movePos = Console.ReadLine();

        DecodePosition(whitePos, out int whiteFile, out int whiteRank);
        DecodePosition(blackPos, out int blackFile, out int blackRank);
        DecodePosition(movePos, out int moveFile, out int moveRank);

        if ((whiteFile == blackFile && whiteRank == blackRank) ||
            (whiteFile == moveFile && whiteRank == moveRank))
        {
            Console.WriteLine("Ошибка: позиции фигур совпадают!");
            return;
        }

        bool canMove = CanQueenMove(whiteFile, whiteRank, moveFile, moveRank) &&
                      !IsKingAttacking(blackFile, blackRank, moveFile, moveRank);

        Console.WriteLine($"Ферзь может сделать ход: {canMove}");
    }

    static void DecodePosition(string position, out int file, out int rank)
    {
        if (position.Length != 2)
        {
            throw new ArgumentException("Неверный формат позиции");
        }

        file = position[0] - 'a' + 1;
        rank = position[1] - '0';

        if (file < 1 || file > 8 || rank < 1 || rank > 8)
        {
            throw new ArgumentException("Позиция вне доски");
        }
    }

    static bool CanQueenMove(int fromFile, int fromRank, int toFile, int toRank)
    {
        return CanRookMove(fromFile, fromRank, toFile, toRank) ||
               CanBishopMove(fromFile, fromRank, toFile, toRank);
    }

    static bool CanRookMove(int fromFile, int fromRank, int toFile, int toRank)
    {
        return fromFile == toFile || fromRank == toRank;
    }

    static bool CanBishopMove(int fromFile, int fromRank, int toFile, int toRank)
    {
        return Math.Abs(fromFile - toFile) == Math.Abs(fromRank - toRank);
    }

    static bool IsKingAttacking(int kingFile, int kingRank, int targetFile, int targetRank)
    {
        return Math.Abs(kingFile - targetFile) <= 1 &&
               Math.Abs(kingRank - targetRank) <= 1;
    }
}