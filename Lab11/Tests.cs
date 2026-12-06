using System;
using System.Collections;
using System.Collections.Generic;
using OopModels;

static class Tests
{
    static void Check(bool condition, string name)
    {
        if (!condition)
            throw new Exception("Тест не пройден: " + name);
        Console.WriteLine("OK: " + name);
    }

    static void CheckCollection(IDictionary dict)
    {
        Republic republic = new Republic("Б", "Азия", 10, "Анна");
        dict.Add("Б", republic);
        dict.Add("А", new Kingdom("А", "Европа", 20, "Виктор", "Первая"));
        Check(CollectionMenu.CountRepublics(dict) == 1 && CollectionMenu.Monarchies(dict).Length == 1
            && CollectionMenu.KingdomPopulation(dict) == 20, dict.GetType().Name + ": запросы");
        string[] keys = CollectionMenu.SortedKeys(dict);
        Check(keys[0] == "А" && Array.BinarySearch(keys, "Б", StringComparer.Ordinal) == 1
            && Array.BinarySearch(keys, "Я", StringComparer.Ordinal) < 0, "сортировка и поиск");
        IDictionary copy = CollectionMenu.Copy(dict);
        State copied = (State)copy["Б"];
        Check(copied.Equals(republic) && !ReferenceEquals(copied, republic), "глубокая копия элемента");
        copied.Note.Text = "новая заметка";
        Check(republic.Note.Text == "", "независимая заметка");
        dict.Remove("Б");
        Check(!dict.Contains("Б") && copy.Contains("Б"), "удаление и независимость коллекций");
    }

    public static void Run()
    {
        CheckCollection(new SortedList(StringComparer.Ordinal));
        CheckCollection(new Dictionary<string, State>(StringComparer.Ordinal));
        TestCollections collections = new TestCollections(1000);
        Check(collections.Count == 1000, "генерация тысячи элементов");
        foreach (int index in new int[] { 0, 500, 999 })
        {
            Republic target = collections.GetCopy(index);
            foreach (bool result in collections.Contains(target))
                Check(result, "поиск копии элемента " + index);
        }
        Republic absent = new Republic("Нет в записи", "Азия", 20, "Анна");
        foreach (bool result in collections.Contains(absent))
            Check(!result, "отсутствующий элемент");
        Check(collections.Add(absent) && !collections.Add(absent) && collections.Count == 1001,
            "добавление без дублирования");
        Check(collections.Remove(absent.BaseState) && !collections.Remove(absent.BaseState)
            && collections.Count == 1000, "удаление из всех коллекций");
        foreach (bool result in collections.Contains(absent))
            Check(!result, "поиск после удаления");
    }
}
