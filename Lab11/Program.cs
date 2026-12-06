using System;
using System.Collections;
using System.Collections.Generic;
using OopModels;

class Program
{
    static void AddExamples(IDictionary collection)
    {
        State[] countries = {
            new Kingdom("Лесное", "Европа", 155000, "Анна", "Северная"),
            new State("Мирное", "Европа", 65000),
            new Republic("Восточная", "Азия", 250000, "Александр"),
            new Monarchy("Западная", "Азия", 140000, "Виктор")
        };
        foreach (State country in countries)
            collection.Add(country.Name, country);
    }

    static void Main(string[] args)
    {
        if (args.Length != 0 && args[0] == "--test")
        {
            Tests.Run();
            return;
        }

        Console.WriteLine("Лабораторная №11, вариант 28. Иерархия №10: государства.");
        SortedList sorted = new SortedList(StringComparer.Ordinal);
        Dictionary<string, State> dictionary = new Dictionary<string, State>(StringComparer.Ordinal);
        AddExamples(sorted);
        AddExamples(dictionary);
        while (true)
        {
            Console.WriteLine("\n1. SortedList (необобщённый)");
            Console.WriteLine("2. Dictionary<string, State> (обобщённый)");
            Console.WriteLine("3. Поиск в 4 коллекциях из 1000 элементов");
            Console.WriteLine("0. Выход");
            string choice = Console.ReadLine();
            if (choice == null || choice == "0")
                return;
            if (choice == "1")
                CollectionMenu.Run(sorted);
            else if (choice == "2")
                CollectionMenu.Run(dictionary);
            else if (choice == "3")
                new TestCollections(1000).PrintMeasurements();
            else
                Console.WriteLine("Выберите пункт от 0 до 3.");
        }
    }
}
