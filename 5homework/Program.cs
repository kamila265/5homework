using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 6.2 Умножение матриц");
        int[,] a = { { 1, 2 }, { 3, 4 } };
        int[,] b = { { 5, 6 }, { 7, 8 } };

        int[,] result = MultiplyMatrices(a, b);
        PrintMatrix(result);
    }

    static int[,] MultiplyMatrices(int[,] a, int[,] b)
    {
        int rowsA = a.GetLength(0), colsA = a.GetLength(1);
        int rowsB = b.GetLength(0), colsB = b.GetLength(1);
        int[,] res = new int[rowsA, colsB];

        for (int i = 0; i < rowsA; i++)
        for (int j = 0; j < colsB; j++)
        for (int k = 0; k < colsA; k++)
            res[i, j] += a[i, k] * b[k, j];

        return res;
    }

    static void PrintMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
                Console.Write(matrix[i, j] + "\t");
            Console.WriteLine();
        }
    }
}