
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Student
{
    public string Surname;
    public string Name;
    public int BirthYear;
    public string Exam;
    public int Points;

    public Student(string surname, string name, int birthYear, string exam, int points)
    {
        Surname = surname;
        Name = name;
        BirthYear = birthYear;
        Exam = exam;
        Points = points;
    }

    public override string ToString()
    {
        return $"{Surname} {Name}, {BirthYear}, {Exam}, {Points} баллов";
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();

        Dictionary<string, Student> studentDictionary =
            new Dictionary<string, Student>();

        string fileName = "students.txt";

        // Чтение студентов из файла
        if (File.Exists(fileName))
        {
            string[] lines = File.ReadAllLines(fileName);

            foreach (string line in lines)
            {
                string[] data = line.Split(';');

                if (data.Length == 5)
                {
                    Student student = new Student(
                        data[0],
                        data[1],
                        int.Parse(data[2]),
                        data[3],
                        int.Parse(data[4])
                    );

                    students.Add(student);

                    string key = student.Surname + " " + student.Name;
                    studentDictionary[key] = student;
                }
            }
        }

        while (true)
        {
            Console.WriteLine("\n===== МЕНЮ =====");
            Console.WriteLine("1. Показать студентов");
            Console.WriteLine("2. Новый студент");
            Console.WriteLine("3. Удалить");
            Console.WriteLine("4. Сортировать");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    foreach (Student student in students)
                    {
                        Console.WriteLine(student);
                    }
                    break;

                case "2":
                    Console.Write("Фамилия: ");
                    string surname = Console.ReadLine();

                    Console.Write("Имя: ");
                    string name = Console.ReadLine();

                    Console.Write("Год рождения: ");
                    int year = int.Parse(Console.ReadLine());

                    Console.Write("Экзамен: ");
                    string exam = Console.ReadLine();

                    Console.Write("Баллы: ");
                    int points = int.Parse(Console.ReadLine());

                    Student newStudent = new Student(
                        surname, name, year, exam, points
                    );

                    students.Add(newStudent);

                    string newKey = surname + " " + name;
                    studentDictionary[newKey] = newStudent;

                    Console.WriteLine("Студент добавлен!");
                    break;

                case "3":
                    Console.Write("Введите фамилию: ");
                    string deleteSurname = Console.ReadLine();

                    Console.Write("Введите имя: ");
                    string deleteName = Console.ReadLine();

                    Student foundStudent = students.FirstOrDefault(
                        s => s.Surname == deleteSurname &&
                             s.Name == deleteName
                    );

                    if (foundStudent != null)
                    {
                        students.Remove(foundStudent);

                        string key = deleteSurname + " " + deleteName;
                        studentDictionary.Remove(key);

                        Console.WriteLine("Студент удалён!");
                    }
                    else
                    {
                        Console.WriteLine("Студент не найден!");
                    }
                    break;

                case "4":
                    students.Sort((a, b) => a.Points.CompareTo(b.Points));

                    Console.WriteLine("Студенты отсортированы!");
                    foreach (Student student in students)
                    {
                        Console.WriteLine(student);
                    }
                    break;

                case "5":
                    // Сохранение студентов в файл
                    using (StreamWriter writer = new StreamWriter(fileName))
                    {
                        foreach (Student student in students)
                        {
                            writer.WriteLine(
                                $"{student.Surname};{student.Name};" +
                                $"{student.BirthYear};{student.Exam};{student.Points}"
                            );
                        }
                    }

                    Console.WriteLine("Данные сохранены. Выход.");
                    return;

                default:
                    Console.WriteLine("Неверная команда!");
                    break;
            }
        }
    }
}
