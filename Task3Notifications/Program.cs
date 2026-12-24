using System;
using System.Collections.Generic;
namespace Task3Notifications;
public delegate string Formatter(string text);

public static class Formatters
{
    public static string Prefix(string text) => "[LOG] " + text;

    public static string ToUpper(string text) => text.ToUpperInvariant();

    public static string WithLength(string text) => $"{text} ({text.Length})";
}

public static class Program
{
    // Возвращает результат КАЖДОГО подписчика по порядку; null -> пустой массив
    private static string[] RunAll(Formatter pipeline, string text)
    {
        if (pipeline is null)
        {
            return Array.Empty<string>();
        }

        var results = new List<string>();

        foreach (Formatter formatter in pipeline.GetInvocationList())
        {
            results.Add(formatter(text));
        }

        return results.ToArray();
    }

    private static void PrintAll(string label, string[] results)
    {
        Console.WriteLine(label);
        foreach (string line in results)
        {
            Console.WriteLine(line);
        }
    }

    public static void Main()
    {
        Formatter pipeline = Formatters.Prefix;
        pipeline += Formatters.ToUpper;
        pipeline += Formatters.WithLength;

        Console.WriteLine($"Прямой вызов: {pipeline("delegates")}");
        PrintAll("RunAll:", RunAll(pipeline, "delegates"));

        pipeline -= Formatters.ToUpper;

        PrintAll("После удаления ToUpper:", RunAll(pipeline, "delegates"));
    }
}