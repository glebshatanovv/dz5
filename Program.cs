using System.Linq;
using System;
using System.Collections.Generic;

class Program
{
    // Метод печати матрицы
    static void PrintMatrix(LinkedList<LinkedList<int>> matrix)
    {
        foreach (LinkedList<int> row in matrix)
        {
            foreach (int value in row)
            {
                Console.Write(value + "\t");
            }

            Console.WriteLine();
        }
    }

    // Метод умножения двух матриц
    static LinkedList<LinkedList<int>> MultiplyMatrix(
        LinkedList<LinkedList<int>> A,
        LinkedList<LinkedList<int>> B)
    {
        int rowsA = A.Count;
        int colsA = A.First.Value.Count;
        int rowsB = B.Count;
        int colsB = B.First.Value.Count;

        // Проверка возможности умножения
        if (colsA != rowsB)
            throw new ArgumentException("Умножение матриц невозможно!");

        LinkedList<LinkedList<int>> result =
            new LinkedList<LinkedList<int>>();

        // Преобразуем строки матриц в списки для удобного доступа
        List<LinkedList<int>> listA = new List<LinkedList<int>>(A);
        List<LinkedList<int>> listB = new List<LinkedList<int>>(B);

        for (int i = 0; i < rowsA; i++)
        {
            LinkedList<int> row = new LinkedList<int>();

            for (int j = 0; j < colsB; j++)
            {
                int sum = 0;

                for (int k = 0; k < colsA; k++)
                {
                    int a = listA[i].ElementAt(k);
                    int b = listB[k].ElementAt(j);

                    sum += a * b;
                }

                row.AddLast(sum);
            }

            result.AddLast(row);
        }

        return result;
    }

    static void Main()
    {
        // Первая матрица
        LinkedList<LinkedList<int>> A =
            new LinkedList<LinkedList<int>>();

        A.AddLast(new LinkedList<int>(new int[] { 1, 2, 3 }));
        A.AddLast(new LinkedList<int>(new int[] { 4, 5, 6 }));

        // Вторая матрица
        LinkedList<LinkedList<int>> B =
            new LinkedList<LinkedList<int>>();

        B.AddLast(new LinkedList<int>(new int[] { 7, 8 }));
        B.AddLast(new LinkedList<int>(new int[] { 9, 10 }));
        B.AddLast(new LinkedList<int>(new int[] { 11, 12 }));

        Console.WriteLine("Первая матрица:");
        PrintMatrix(A);

        Console.WriteLine("\nВторая матрица:");
        PrintMatrix(B);

        // Умножение матриц
        LinkedList<LinkedList<int>> C = MultiplyMatrix(A, B);

        Console.WriteLine("\nРезультат умножения:");
        PrintMatrix(C);
    }
}
