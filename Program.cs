using System;
using System.Collections.Generic;
using System.Net.Http;
using System.IO;

class Program
{
    static async System.Threading.Tasks.Task Main()
    {
        List<int> pictures = new List<int>();

        // Создаём папку для картинок
        Directory.CreateDirectory("Images");

        // Скачиваем 32 картинки и добавляем каждую дважды
        using (HttpClient client = new HttpClient())
        {
            for (int i = 1; i <= 32; i++)
            {
                string url = $"https://picsum.photos/seed/card{i}/200/200";
                string path = $"Images/{i}.jpg";

                byte[] image = await client.GetByteArrayAsync(url);
                await File.WriteAllBytesAsync(path, image);

                pictures.Add(i);
                pictures.Add(i);
            }
        }

        // Вывод исходного списка
        Console.WriteLine("Исходный список:");

        foreach (int number in pictures)
        {
            Console.Write(number + " ");
        }

        // Перемешивание списка
        Random random = new Random();

        for (int i = pictures.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);

            int temp = pictures[i];
            pictures[i] = pictures[j];
            pictures[j] = temp;
        }

        // Вывод перемешанного списка
        Console.WriteLine("\n\nПеремешанный список:");

        foreach (int number in pictures)
        {
            Console.Write(number + " ");
        }

        Console.WriteLine("\n\nВсего картинок в списке: " + pictures.Count);
    }
}