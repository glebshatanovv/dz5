using System;
using System.IO;

class Program
{
    // Метод подсчёта гласных и согласных букв
    static void CountLetters(char[] symbols, out int a, out int b)
    {
        a = 0;
        b = 0;

        string aLetters = "аеёиоуыэюяАЕЁИОУЫЭЮЯ";

        foreach (char c in symbols)
        {
            if (char.IsLetter(c))
            {
                if (aLetters.Contains(c))
                    a++;
                else
                    b++;
            }
        }
    }

    static void Main(string[] args)
    {
        try
        {
            // Чтение содержимого файла в массив символов
            char[] symbols = File.ReadAllText("filename.txt").ToCharArray();

            // Подсчёт букв
            CountLetters(symbols, out int a, out int b);

            Console.WriteLine($"Количество гласных букв: {a}");
            Console.WriteLine($"Количество согласных букв: {b}");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл не найден!");
        }
        catch (IOException)
        {
            Console.WriteLine("Ошибка при чтении файла!");
        }
    }
}