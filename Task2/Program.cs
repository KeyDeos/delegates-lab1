using System;
using System.Collections.Generic;

namespace Task2;
public static class Program
{

    private static int[] Filter(int[] source, Predicate<int> predicate)
    {
        var result = new List<int>();

        foreach (int item in source)
        {
            if (predicate(item))
            {
                result.Add(item);
            }
        }

        return result.ToArray();
    }

    private static void PrintFiltered(string label, int[] source, Predicate<int> predicate) =>
        Console.WriteLine($"{label}: {string.Join(", ", Filter(source, predicate))}");

    public static void Main()
    {
        int[] numbers = { -4, -1, 0, 3, 7, 8, 12 };

        PrintFiltered("Положительные", numbers, x => x > 0);
        PrintFiltered("Чётные", numbers, x => x % 2 == 0);
        PrintFiltered("Больше 5", numbers, x => x > 5);
    }
}