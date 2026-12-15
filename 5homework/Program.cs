using System;
using System.Collections.Generic;
using System.Linq;

class Grandma
{
    public string Name { get; set; }
    public int Age { get; set; }
    public Dictionary<string, string> Diseases { get; set; } = new Dictionary<string, string>();
}

class Hospital
{
    public string Name { get; set; }
    public List<string> TreatedDiseases { get; set; } = new List<string>();
    public int Capacity { get; set; }
    public Stack<Grandma> Patients { get; set; } = new Stack<Grandma>();
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 3");
        var hospitals = new List<Hospital>
        {
            new Hospital { Name = "Городская", TreatedDiseases = new List<string>{"Простуда", "Грипп"}, Capacity = 2 },
            new Hospital { Name = "Кардио", TreatedDiseases = new List<string>{"Аритмия", "Гипертония"}, Capacity = 1 }
        };
        var queue = new Queue<Grandma>();

        while (true)
        {
            Console.WriteLine("1 - Добавить бабушку, 2 - Распределить, 3 - Статус, 0 - Выход");
            string input = Console.ReadLine();
            if (input == "0") break;

            if (input == "1")
            {
                Console.Write("Имя, возраст: ");
                var p = Console.ReadLine().Split(' ');
                var g = new Grandma { Name = p[0], Age = int.Parse(p[1]) };
                Console.Write("Болезни (через запятую, пусто - нет): ");
                string dis = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(dis))
                    foreach (var d in dis.Split(','))
                        g.Diseases[d.Trim()] = "Лекарство";
                queue.Enqueue(g);
            }
            else if (input == "2")
            {
                while (queue.Count > 0)
                {
                    var g = queue.Dequeue();
                    Hospital target = null;

                    if (g.Diseases.Count == 0)
                    {
                        target = hospitals.FirstOrDefault(h => h.Patients.Count < h.Capacity);
                    }
                    else
                    {
                        target = hospitals.FirstOrDefault(h =>
                            h.Patients.Count < h.Capacity &&
                            h.TreatedDiseases.Intersect(g.Diseases.Keys).Count() > g.Diseases.Count * 0.5);
                    }

                    if (target != null) target.Patients.Push(g);
                    else Console.WriteLine($"{g.Name} остаётся на улице плакать.");
                }
            }
            else if (input == "3")
            {
                foreach (var h in hospitals)
                {
                    double fill = (double)h.Patients.Count / h.Capacity * 100;
                    Console.WriteLine($"{h.Name}: {string.Join(", ", h.TreatedDiseases)} | Пациентов: {h.Patients.Count}/{h.Capacity} ({fill:F1}%)");
                    foreach (var p in h.Patients) Console.WriteLine($"  - {p.Name}");
                }
            }
        }
    }
}