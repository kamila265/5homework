using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 1");
        List<int> list = new List<int>();
        for (int i = 0; i < 32; i++) { list.Add(i); list.Add(i); }

        Console.WriteLine("Изначальный: " + string.Join(", ", list));
        Random rnd = new Random();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rnd.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        Console.WriteLine("Перемешанный: " + string.Join(", ", list));
    }
}