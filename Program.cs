using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    // Метод подсчёта гласных и согласных букв
    static void CountLetters(List<char> symbols, out int vowels, out int consonants)
    {
        vowels = 0;
        consonants = 0;

        string vowelLetters = "аеёиоуыэюяАЕЁИОУЫЭЮЯ";

        foreach (char c in symbols)
        {
            if (char.IsLetter(c))
            {
                if (vowelLetters.Contains(c))
                    vowels++;
                else
                    consonants++;
            }
        }
    }

    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Укажите имя файла!");
            return;
        }

        try
        {
            // Чтение файла
            string text = File.ReadAllText(args[0]);

            // Создание коллекции List<char>
            List<char> symbols = new List<char>(text.ToCharArray());

            // Подсчёт букв
            CountLetters(symbols, out int vowels, out int consonants);

            Console.WriteLine("Количество гласных букв: " + vowels);
            Console.WriteLine("Количество согласных букв: " + consonants);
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