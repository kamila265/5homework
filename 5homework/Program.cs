using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Student
{
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public int BirthYear { get; set; }
    public string Exam { get; set; }
    public int Score { get; set; }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 2");
        string filePath = "students.txt";
        if (!File.Exists(filePath))
            File.WriteAllLines(filePath, new[] { "Иванов;Иван;2003;Математика;85", "Петров;Петр;2004;Физика;90" });

        List<Student> students = File.ReadAllLines(filePath)
            .Select(l => l.Split(';'))
            .Select(p => new Student { LastName = p[0], FirstName = p[1], BirthYear = int.Parse(p[2]), Exam = p[3], Score = int.Parse(p[4]) })
            .ToList();

        while (true)
        {
            Console.WriteLine("Команды: Новый студент | Удалить | Сортировать | Выход");
            string cmd = Console.ReadLine();
            if (cmd == "Выход") break;

            if (cmd == "Новый студент")
            {
                Console.Write("Фамилия Имя Год Экзамен Баллы (через пробел): ");
                var p = Console.ReadLine().Split(' ');
                students.Add(new Student { LastName = p[0], FirstName = p[1], BirthYear = int.Parse(p[2]), Exam = p[3], Score = int.Parse(p[4]) });
            }
            else if (cmd == "Удалить")
            {
                Console.Write("Введите Фамилию и Имя: ");
                var p = Console.ReadLine().Split(' ');
                students.RemoveAll(s => s.LastName == p[0] && s.FirstName == p[1]);
            }
            else if (cmd == "Сортировать")
            {
                students = students.OrderBy(s => s.Score).ToList();
                foreach (var s in students) Console.WriteLine($"{s.LastName} {s.FirstName} - {s.Score}");
            }
        }
    }
}