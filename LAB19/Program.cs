using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Program
{
    private static readonly char[] Vowels = {
        'а','е','є','и','і','ї','о','у','ю','я',
        'a','e','i','o','u','y'
    };
    private static readonly HashSet<char> VowelSet = new HashSet<char>(Vowels);

    static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        string input = GetValidInput();
        AnalyzeVowels(input);
    }

    static string GetValidInput()
    {
        string input;
        do
        {
            Console.Write("Введіть рядок: ");
            input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Рядок не може бути пустим!");
            }

        } while (string.IsNullOrWhiteSpace(input));

        return input;
    }

    static void AnalyzeVowels(string input)
    {
        string lowerInput = input.ToLowerInvariant();

        int[] counts = new int[Vowels.Length];
        int totalCount = 0;

        var enumerator = StringInfo.GetTextElementEnumerator(lowerInput);
        while (enumerator.MoveNext())
        {
            string grapheme = enumerator.GetTextElement();
            if (grapheme.Length == 1)
            {
                char c = grapheme[0];
                if (VowelSet.Contains(c))
                {
                    totalCount++;
                    for (int i = 0; i < Vowels.Length; i++)
                    {
                        if (Vowels[i] == c)
                        {
                            counts[i]++;
                            break;
                        }
                    }
                }
            }
        }

        Console.WriteLine("\nРезультати:");
        Console.WriteLine("Загальна кількість голосних: " + totalCount);
        Console.WriteLine("Кількість кожної голосної:");
        for (int i = 0; i < Vowels.Length; i++)
        {
            Console.WriteLine($"{Vowels[i]} : {counts[i]}");
        }
    }
}