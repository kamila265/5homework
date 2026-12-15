using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 6.3");
        Random rnd = new Random();
        int[,] temperature = new int[12, 30];

        for (int i = 0; i < 12; i++)
        for (int j = 0; j < 30; j++)
            temperature[i, j] = rnd.Next(-20, 35);

        double[] averages = CalculateMonthlyAverages(temperature);
        Array.Sort(averages);

        for (int i = 0; i < 12; i++)
            Console.WriteLine($"Месяц {i + 1}: {averages[i]:F2}");
    }

    static double[] CalculateMonthlyAverages(int[,] temp)
    {
        double[] averages = new double[12];
        for (int i = 0; i < 12; i++)
        {
            double sum = 0;
            for (int j = 0; j < 30; j++)
                sum += temp[i, j];
            averages[i] = sum / 30.0;
        }
        return averages;
    }
}