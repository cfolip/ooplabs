using System;
using System.Collections;
using System.Collections.Generic;
using OopModels;

static class CollectionMenu
{
    private static readonly StringComparer Order = StringComparer.Ordinal;

    public static IDictionary Copy(IDictionary source)
    {
        IDictionary result;
        if (source is SortedList)
            result = new SortedList(Order);
        else
            result = new Dictionary<string, State>(Order);
        foreach (DictionaryEntry item in source)
            result.Add(item.Key, ((State)item.Value).Clone());
        return result;
    }

    public static int CountRepublics(IDictionary source)
    {
        int count = 0;
        foreach (DictionaryEntry item in source)
            if (item.Value is Republic)
                count++;
        return count;
    }

    public static State[] Monarchies(IDictionary source)
    {
        List<State> result = new List<State>();
        foreach (DictionaryEntry item in source)
            if (item.Value is Monarchy)
                result.Add((State)item.Value);
        return result.ToArray();
    }

    public static long KingdomPopulation(IDictionary source)
    {
        long population = 0;
        foreach (DictionaryEntry item in source)
            if (item.Value is Kingdom)
                population += ((State)item.Value).Population;
        return population;
    }

    public static string[] SortedKeys(IDictionary source)
    {
        string[] keys = new string[source.Count];
        source.Keys.CopyTo(keys, 0);
        Array.Sort(keys, Order);
        return keys;
    }

    static void Print(IDictionary source)
    {
        foreach (DictionaryEntry item in source)
            Console.WriteLine(item.Key + " → " + item.Value);
        if (source.Count == 0)
            Console.WriteLine("Коллекция пуста.");
    }

    public static void Run(IDictionary source)
    {
        while (true)
        {
            Console.WriteLine("\n1. Добавить  2. Удалить  3. Запросы  4. Перебор");
            Console.WriteLine("5. Глубокая копия  6. Сортировка и поиск  0. Назад");
            string choice = Console.ReadLine();
            if (choice == null || choice == "0")
                return;

            if (choice == "1")
            {
                Console.WriteLine("Тип: 1 — государство, 2 — республика, 3 — монархия, 4 — королевство.");
                string type = Console.ReadLine();
                if (type == null)
                    return;
                State country;
                switch (type)
                {
                    case "1": country = new State(); break;
                    case "2": country = new Republic(); break;
                    case "3": country = new Monarchy(); break;
                    case "4": country = new Kingdom(); break;
                    default: Console.WriteLine("Неизвестный тип."); continue;
                }
                try
                {
                    country.Init();
                }
                catch (InvalidOperationException)
                {
                    return;
                }
                if (source.Contains(country.Name))
                    Console.WriteLine("Это название уже существует.");
                else
                {
                    source.Add(country.Name, country);
                    Console.WriteLine("Добавлено.");
                }
            }
            else if (choice == "2")
            {
                Console.Write("Название для удаления: ");
                string key = Console.ReadLine();
                if (key == null)
                    return;
                if (source.Contains(key))
                {
                    source.Remove(key);
                    Console.WriteLine("Удалено.");
                }
                else
                    Console.WriteLine("Государство не найдено.");
            }
            else if (choice == "3")
            {
                Console.WriteLine("Число республик: " + CountRepublics(source));
                Console.WriteLine("Монархии и королевства:");
                State[] monarchies = Monarchies(source);
                if (monarchies.Length == 0)
                    Console.WriteLine("Нет.");
                foreach (State country in monarchies)
                    country.Show();
                Console.WriteLine("Суммарное население королевств: " + KingdomPopulation(source));
            }
            else if (choice == "4")
            {
                Print(source);
            }
            else if (choice == "5")
            {
                Console.WriteLine("Глубокая копия:");
                Print(Copy(source));
            }
            else if (choice == "6")
            {
                string[] keys = SortedKeys(source);
                Console.WriteLine(source is SortedList ? "SortedList хранит ключи по порядку:" :
                    "Отсортированный список ключей Dictionary:");
                foreach (string key in keys)
                    Console.WriteLine(source[key]);
                Console.Write("Название для поиска: ");
                string target = Console.ReadLine();
                if (target == null)
                    return;
                int index = Array.BinarySearch(keys, target, Order);
                Console.WriteLine(index >= 0 ? source[keys[index]].ToString() : "Государство не найдено.");
            }
            else
                Console.WriteLine("Выберите пункт от 0 до 6.");
        }
    }
}
