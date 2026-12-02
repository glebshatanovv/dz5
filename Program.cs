
using System;
using System.Collections.Generic;
using System.Linq;

// Класс бабушки
class Grandma
{
    public string Name { get; set; }
    public int Age { get; set; }

    // Болезни и лекарства
    public Dictionary<string, string> Diseases { get; set; }

    public Grandma(string name, int age)
    {
        Name = name;
        Age = age;
        Diseases = new Dictionary<string, string>();
    }

    public override string ToString()
    {
        if (Diseases.Count == 0)
            return $"{Name}, {Age} лет (болезней нет)";

        string info = string.Join(", ",
            Diseases.Select(d => $"{d.Key} - {d.Value}"));

        return $"{Name}, {Age} лет. Болезни: {info}";
    }
}

// Класс больницы
class Hospital
{
    public string Name { get; set; }

    public List<string> Diseases { get; set; }

    public int Capacity { get; set; }

    // Бабушки, находящиеся в больнице
    public Stack<Grandma> Patients { get; set; }

    public Hospital(string name, int capacity,
                    List<string> diseases)
    {
        Name = name;
        Capacity = capacity;
        Diseases = diseases;
        Patients = new Stack<Grandma>();
    }

    // Проверка свободных мест
    public bool HasFreePlaces()
    {
        return Patients.Count < Capacity;
    }

    // Проверка, лечит ли больница болезни бабушки
    public bool CanTreat(Grandma grandma)
    {
        if (!HasFreePlaces())
            return false;

        // Если болезней нет, подходит любая свободная больница
        if (grandma.Diseases.Count == 0)
            return true;

        int treated = 0;

        foreach (string disease in grandma.Diseases.Keys)
        {
            if (Diseases.Contains(disease))
                treated++;
        }

        // Больница должна лечить более 50% болезней
        return treated * 2 > grandma.Diseases.Count;
    }

    // Добавление бабушки в больницу
    public void AddGrandma(Grandma grandma)
    {
        Patients.Push(grandma);
    }

    // Процент заполненности больницы
    public double GetOccupancy()
    {
        return (double)Patients.Count / Capacity * 100;
    }
}

class Program
{
    static void Main()
    {
        // Создаём стек больниц
        Stack<Hospital> hospitals = new Stack<Hospital>();

        // Создаём больницы
        hospitals.Push(new Hospital(
            "Городская больница",
            3,
            new List<string> { "Грипп", "Диабет", "Давление" }
        ));

        hospitals.Push(new Hospital(
            "Центральная клиника",
            2,
            new List<string> { "Артрит", "Грипп", "Сердце" }
        ));

        hospitals.Push(new Hospital(
            "Медицинский центр",
            4,
            new List<string> { "Диабет", "Сердце", "Артрит" }
        ));

        // Очередь бабушек
        Queue<Grandma> queue = new Queue<Grandma>();

        // Общий список всех бабушек
        List<Grandma> allGrandmas = new List<Grandma>();

        Console.Write("Сколько бабушек поступает? ");
        int count;

        if (!int.TryParse(Console.ReadLine(), out count) || count < 0)
        {
            Console.WriteLine("Неверное количество!");
            return;
        }

        // Ввод информации о бабушках
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nБабушка №{i + 1}");

            Console.Write("Имя: ");
            string name = Console.ReadLine();

            Console.Write("Возраст: ");
            if (!int.TryParse(Console.ReadLine(), out int age) || age < 0)
            {
                Console.WriteLine("Неверный возраст!");
                i--;
                continue;
            }

            Grandma grandma = new Grandma(name, age);

            Console.Write("Количество болезней: ");

            if (!int.TryParse(Console.ReadLine(), out int diseaseCount)
                || diseaseCount < 0)
            {
                Console.WriteLine("Неверное количество!");
                i--;
                continue;
            }

            // Ввод болезней и лекарств
            for (int j = 0; j < diseaseCount; j++)
            {
                Console.Write("Название болезни: ");
                string disease = Console.ReadLine();

                Console.Write("Лекарство: ");
                string medicine = Console.ReadLine();

                grandma.Diseases[disease] = medicine;
            }

            queue.Enqueue(grandma);
            allGrandmas.Add(grandma);
        }

        // Распределение бабушек по больницам
        Console.WriteLine("\n===== РАСПРЕДЕЛЕНИЕ =====");

        while (queue.Count > 0)
        {
            Grandma grandma = queue.Dequeue();

            bool admitted = false;

            // Перебираем больницы в порядке стека
            foreach (Hospital hospital in hospitals)
            {
                if (hospital.CanTreat(grandma))
                {
                    hospital.AddGrandma(grandma);

                    Console.WriteLine(
                        $"{grandma.Name} поступила в больницу: {hospital.Name}"
                    );

                    admitted = true;
                    break;
                }
            }

            if (!admitted)
            {
                Console.WriteLine(
                    $"{grandma.Name} осталась на улице плакать!"
                );
            }
        }

        // Вывод всех бабушек
        Console.WriteLine("\n===== СПИСОК ВСЕХ БАБУШЕК =====");

        foreach (Grandma grandma in allGrandmas)
        {
            Console.WriteLine(grandma);
        }

        // Вывод информации о больницах
        Console.WriteLine("\n===== СПИСОК БОЛЬНИЦ =====");

        foreach (Hospital hospital in hospitals)
        {
            Console.WriteLine($"\nБольница: {hospital.Name}");

            Console.WriteLine(
                "Лечит болезни: " +
                string.Join(", ", hospital.Diseases)
            );

            Console.WriteLine(
                $"Бабушек в больнице: {hospital.Patients.Count}"
            );

            Console.WriteLine(
                $"Вместимость: {hospital.Capacity}"
            );

            Console.WriteLine(
                $"Заполненность: {hospital.GetOccupancy():F2}%"
            );

            Console.WriteLine("Находятся в больнице:");

            foreach (Grandma grandma in hospital.Patients)
            {
                Console.WriteLine(grandma.Name);
            }
        }
    }
}
