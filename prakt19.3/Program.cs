using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<string> uniqueVisitors = new HashSet<string>();

        Console.WriteLine("Введите имена посетителей (пусто — конец):");

        while (true)
        {
            string visitor = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(visitor))
                break;

            uniqueVisitors.Add(visitor);
        }

        Console.WriteLine($"\nУникальных посетителей: {uniqueVisitors.Count}");
        Console.ReadLine();
    }
}