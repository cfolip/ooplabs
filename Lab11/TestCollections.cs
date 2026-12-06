using System;
using System.Collections.Generic;
using System.Diagnostics;
using OopModels;

class TestCollections
{
    private readonly List<Republic> values = new List<Republic>();
    private readonly List<string> valueStrings = new List<string>();
    private readonly Dictionary<State, Republic> countries = new Dictionary<State, Republic>();
    private readonly Dictionary<string, Republic> stringKeys = new Dictionary<string, Republic>();

    public int Count { get { return values.Count; } }

    public TestCollections(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));
        for (int i = 0; i < count; i++)
            Add(new Republic("Страна " + i.ToString("D4"), "Европа", 100000 + i, "Анна"));
    }

    public bool Add(Republic value)
    {
        State key = value.BaseState;
        if (countries.ContainsKey(key))
            return false;
        Republic copy = new Republic(value);
        values.Add(copy);
        valueStrings.Add(copy.ToString());
        countries.Add(key, copy);
        stringKeys.Add(key.ToString(), copy);
        return true;
    }

    public bool Remove(State key)
    {
        key = key.BaseState;
        Republic value;
        if (!countries.TryGetValue(key, out value))
            return false;
        values.Remove(value);
        valueStrings.Remove(value.ToString());
        countries.Remove(key);
        stringKeys.Remove(key.ToString());
        return true;
    }

    public Republic GetCopy(int index)
    {
        return new Republic(values[index]);
    }

    public bool[] Contains(Republic target)
    {
        State key = target.BaseState;
        return new bool[] {
            values.Contains(target), valueStrings.Contains(target.ToString()),
            countries.ContainsKey(key), stringKeys.ContainsKey(key.ToString()),
            countries.ContainsValue(target)
        };
    }

    static string Measure(Func<bool> search)
    {
        bool found = search();
        const int repeats = 100;
        Stopwatch clock = Stopwatch.StartNew();
        for (int i = 0; i < repeats; i++)
            found = search();
        clock.Stop();
        return (found ? "да" : "нет") + ", " + (clock.ElapsedTicks / (double)repeats).ToString("0.##");
    }

    public void PrintMeasurements()
    {
        Republic[] queries = {
            GetCopy(0), GetCopy(Count / 2), GetCopy(Count - 1),
            new Republic("Нет в коллекции", "Европа", 1234, "Анна")
        };
        string[] captions = { "Первый", "Центральный", "Последний", "Отсутствующий" };
        Console.WriteLine("\nСреднее число тиков за один поиск (100 повторов):");
        for (int i = 0; i < queries.Length; i++)
        {
            Republic value = queries[i];
            State stateKey = value.BaseState;
            string stringKey = stateKey.ToString();
            string valueString = value.ToString();
            Console.WriteLine("\n" + captions[i] + ": " + value.Name);
            Console.WriteLine("List<Republic>.Contains: " + Measure(() => values.Contains(value)));
            Console.WriteLine("List<string>.Contains: " + Measure(() => valueStrings.Contains(valueString)));
            Console.WriteLine("Dictionary<State,Republic>.ContainsKey: " + Measure(() => countries.ContainsKey(stateKey)));
            Console.WriteLine("Dictionary<string,Republic>.ContainsKey: " + Measure(() => stringKeys.ContainsKey(stringKey)));
            Console.WriteLine("Dictionary<State,Republic>.ContainsValue: " + Measure(() => countries.ContainsValue(value)));
        }
    }
}
