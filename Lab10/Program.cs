using System;
using OopModels;

class Program
{
    static State[] CreateRandomCountries()
    {
        State[] countries = { new State(), new Republic(), new Monarchy(), new Kingdom() };
        foreach (State country in countries)
            country.RandomInit();
        return countries;
    }

    static void Main(string[] args)
    {
        if (args.Length != 0 && args[0] == "--test")
        {
            Tests.Run();
            return;
        }

        State[] countries = CreateRandomCountries();
        Console.WriteLine("Лабораторная №10. Вариант 12.");
        Console.WriteLine("\nОбычный метод ShowNormal:");
        foreach (State country in countries)
            country.ShowNormal();

        Console.WriteLine("\nВиртуальный метод Show:");
        foreach (State country in countries)
            country.Show();

        string continent = "Европа";
        if (args.Length == 0)
        {
            Console.Write("\nКонтинент для поиска монархов (Enter — Европа): ");
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                continent = input.Trim();
        }
        else if (args[0] != "--input")
            continent = args[0];
        Console.WriteLine("\nРеспублик: " + StateQueries.CountRepublics(countries));
        string monarchs = StateQueries.MonarchsIn(countries, continent);
        Console.WriteLine("Монархи (" + continent + "): " + (monarchs == "" ? "нет" : monarchs));
        Console.WriteLine("Суммарное население королевств: " + StateQueries.KingdomPopulation(countries));

        Console.WriteLine("\nСортировка по названию (IComparable):");
        Array.Sort(countries);
        foreach (State country in countries)
            country.Show();

        Console.WriteLine("\nСортировка по населению (IComparer):");
        ByPopulation comparer = new ByPopulation();
        Array.Sort(countries, comparer);
        foreach (State country in countries)
            country.Show();

        State target = (State)countries[1].Clone();
        int index = Array.BinarySearch(countries, target, comparer);
        Console.WriteLine("Бинарный поиск «" + target.Name + "»: индекс " + index);

        Console.WriteLine("\nМассив IInit:");
        IInit[] objects = { new State(), new Republic(), new Monarchy(), new Kingdom(), new Passport() };
        foreach (IInit item in objects)
        {
            item.RandomInit();
            Console.WriteLine(item);
        }

        bool manualInput = args.Length > 0 && args[0] == "--input";
        if (args.Length == 0)
        {
            Console.Write("\nПоказать ручное заполнение? 1 — да, Enter — пропустить: ");
            manualInput = Console.ReadLine() == "1";
        }
        if (manualInput)
        {
            Console.WriteLine("\nРучной Init: республика и отдельный объект Passport.");
            try
            {
                objects[1].Init();
                Console.WriteLine(objects[1]);
                objects[4].Init();
                Console.WriteLine(objects[4]);
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine(error.Message);
            }
        }

        Console.WriteLine("\nКлонирование:");
        State original = countries[0];
        original.Note.Text = "Исходная заметка";
        State deep = (State)original.Clone();
        State shallow = original.ShallowCopy();
        shallow.Note.Text = "Изменена через поверхностную копию";
        Console.WriteLine("Оригинал: " + original.Note.Text);
        Console.WriteLine("Глубокая копия: " + deep.Note.Text);
        Console.WriteLine("Поверхностная копия: " + shallow.Note.Text);
    }
}
