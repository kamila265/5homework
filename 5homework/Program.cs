using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("ДЗ 6.3");
        string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
        Random rnd = new Random();
        var temperatures = new Dictionary<string, int[]>();

        foreach (var month in months)
        {
            int[] days = new int[30];
            for (int i = 0; i < 30; i++) days[i] = rnd.Next(-20, 35);
            temperatures[month] = days;
        }

        var averages = new List<double>();
        foreach (var kvp in temperatures)
        {
            double sum = 0;
            foreach (var t in kvp.Value) sum += t;
            averages.Add(sum / 30.0);
        }
        averages.Sort();

        foreach (var avg in averages) Console.WriteLine($"{avg:F2}");
    }
}