using System;

class Program
{
    // Метод вычисления средней температуры каждого месяца
    static double[] CalculateAverage(double[,] temperature)
    {
        double[] average = new double[12];

        for (int i = 0; i < 12; i++)
        {
            double sum = 0;

            for (int j = 0; j < 30; j++)
            {
                sum += temperature[i, j];
            }

            average[i] = sum / 30;
        }
        return average;
    }

    static void Main()
    {
        Random random = new Random();
        // Создание двумерного массива температур
        double[,] temperature = new double[12, 30];
        for (int i = 0; i < 12; i++)
        {
            for (int j = 0; j < 30; j++)
            {
                temperature[i, j] = random.Next(-30, 36);
            }
        }
        double[] average = CalculateAverage(temperature);
        string[] months =
        {
            "Январь", "Февраль", "Март", "Апрель",
            "Май", "Июнь", "Июль", "Август",
            "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
        };

        Console.WriteLine("Средняя температура за каждый месяц:");

        for (int i = 0; i < 12; i++)
        {
            Console.WriteLine($"{months[i]}: {average[i]:F2} °C");
        }
        // Сортировка средних температур по возрастанию
        Array.Sort(average);
        Console.WriteLine("\nСредние температуры по возрастанию:");
        foreach (double temp in average)
        {
            Console.WriteLine($"{temp:F2} °C");
        }
    }
}