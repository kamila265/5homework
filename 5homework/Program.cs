using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задача 6.1: Подсчет гласных и согласных в файле");
        if (args.Length == 0)
        {
            Console.WriteLine("Укажите путь к файлу аргументом командной строки.");
            return;
        }
        if (!File.Exists(args[0]))
        {
            Console.WriteLine("Файл не найден.");
            return;
        }

        char[] content = File.ReadAllText(args[0]).ToCharArray();
        var (vowels, consonants) = CountLetters(content);
        Console.WriteLine($"Гласных: {vowels}, Согласных: {consonants}");
    }

    static (int, int) CountLetters(char[] array)
    {
        string vowelsStr = "аеёиоуыэюяaeiouyAEIOUYАЕЁИОУЫЭЮЯ";
        int vowels = 0, consonants = 0;

        foreach (char c in array)
        {
            if (char.IsLetter(c))
            {
                if (vowelsStr.IndexOf(c) >= 0)
                    vowels++;
                else
                    consonants++;
            }
        }
        return (vowels, consonants);
    }
}