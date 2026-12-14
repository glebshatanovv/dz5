using System;

class MatrixMultiplication
{
    // Метод печати матрицы
    static void PrintMatrix(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int columns = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Console.Write($"{matrix[i, j],5}");
            }
            Console.WriteLine();
        }
    }

    // Метод умножения матриц
    static int[,] MultiplyMatrices(int[,] first, int[,] second)
    {
        int firstRows = first.GetLength(0);
        int firstColumns = first.GetLength(1);
        int secondRows = second.GetLength(0);
        int secondColumns = second.GetLength(1);

        if (firstColumns != secondRows)
        {
            throw new ArgumentException(
                "Число столбцов первой матрицы должно совпадать с числом строк второй."
            );
        }

        int[,] result = new int[firstRows, secondColumns];

        for (int i = 0; i < firstRows; i++)
        {
            for (int j = 0; j < secondColumns; j++)
            {
                for (int k = 0; k < firstColumns; k++)
                {
                    result[i, j] += first[i, k] * second[k, j];
                }
            }
        }

        return result;
    }

    static void Main()
    {
        int[,] first =
        {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };

        int[,] second =
        {
            { 7, 8 },
            { 9, 10 },
            { 11, 12 }
        };

        int[,] product = MultiplyMatrices(first, second);

        Console.WriteLine("Первая матрица:");
        PrintMatrix(first);

        Console.WriteLine("\nВторая матрица:");
        PrintMatrix(second);

        Console.WriteLine("\nРезультат умножения:");
        PrintMatrix(product);
    }
}