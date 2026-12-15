using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ДЗ 6.1");
        if (args.Length == 0 || !File.Exists(args[0])) return;

        List<char> content = new List<char>(File.ReadAllText(args[0]));
        var (vowels, consonants) = CountLetters(content);
        Console.WriteLine($"Гласных: {vowels}, Согласных: {consonants}");
    }

    static (int, int) CountLetters(List<char> list)
    {
        string vowelsStr = "аеёиоуыэюяaeiouyAEIOUYАЕЁИОУЫЭЮЯ";
        int vowels = 0, consonants = 0;
        foreach (char c in list)
        {
            if (char.IsLetter(c))
            {
                if (vowelsStr.IndexOf(c) >= 0) vowels++;
                else consonants++;
            }
        }
        return (vowels, consonants);
    }
}