using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Метод вычисления средней температуры каждого месяца
    static double[] CalculateAverage(Dictionary<string, double[]> temperature)
    {
        double[] average = new double[12];

        int i = 0;

        foreach (var month in temperature)
        {
            double sum = 0;

            foreach (double temp in month.Value)
            {
                sum += temp;
            }

            average[i] = sum / month.Value.Length;
            i++;
        }

        return average;
    }

    static void Main()
    {
        Random random = new Random();

        // Названия месяцев
        string[] months =
        {
            "Январь", "Февраль", "Март", "Апрель",
            "Май", "Июнь", "Июль", "Август",
            "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
        };

        // Создание словаря
        Dictionary<string, double[]> temperature =
            new Dictionary<string, double[]>();

        // Заполнение словаря случайными температурами
        foreach (string month in months)
        {
            double[] days = new double[30];

            for (int i = 0; i < 30; i++)
            {
                days[i] = random.Next(-20, 36);
            }

            temperature.Add(month, days);
        }

        // Вычисление средних температур
        double[] average = CalculateAverage(temperature);

        // Вывод средней температуры каждого месяца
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