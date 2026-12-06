using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Lab13;
using OopModels;

namespace Lab14
{
    class Program
    {
        static int Main(string[] args)
        {
            var earth = Data.CreateEarth();
            State[] countries = earth.SelectMany(continent => continent.Values).ToArray();
            var capitals = Data.CreateCapitalIndex();

            if (args.Length > 0 && args[0] == "--test")
                return Tests.Run(countries, capitals);

            Console.WriteLine("Лабораторная работа №14. LINQ to Objects. Вариант 12.");
            Console.WriteLine("Часть 1. Земля (Queue) → континенты (Dictionary).");
            foreach (Dictionary<string, State> continent in earth)
            {
                Console.WriteLine("Континент: " + continent.Values.First().Continent);
                foreach (State state in continent.Values)
                    Console.WriteLine($"  {state.Name} ({state.Form}), население: {state.Population}");
            }
            Console.WriteLine();

            ShowPair("Население не менее 8 млн", Queries.SelectQuery(countries), Queries.SelectMethods(countries));
            ShowPair("Union (Европа или население не менее 8 млн)",
                Queries.UnionQuery(countries), Queries.UnionMethods(countries));
            ShowPair("Except (Европа без стран от 8 млн)",
                Queries.ExceptQuery(countries), Queries.ExceptMethods(countries));
            ShowPair("Intersect (Европа, население не менее 8 млн)",
                Queries.IntersectQuery(countries), Queries.IntersectMethods(countries));

            Console.WriteLine("Агрегаты населения (сумма, максимум, минимум, среднее):");
            Console.WriteLine($"  LINQ: {Queries.SumQuery(countries)}; {Queries.MaxQuery(countries)}; " +
                              $"{Queries.MinQuery(countries)}; {Queries.AverageQuery(countries):F2}");
            Console.WriteLine($"  Методы: {Queries.SumMethods(countries)}; {Queries.MaxMethods(countries)}; " +
                              $"{Queries.MinMethods(countries)}; {Queries.AverageMethods(countries):F2}");
            ShowPair("Число стран по континентам", Queries.GroupQuery(countries), Queries.GroupMethods(countries));
            ShowPair("Плотность населения (let)", Queries.DensityQuery(countries), Queries.DensityMethods(countries));
            ShowPair("Страны и столицы (join)",
                Queries.JoinQuery(countries, capitals), Queries.JoinMethods(countries, capitals));

            Console.WriteLine("Тот же отбор с for: " + string.Join("; ", Queries.SelectLoop(countries)));
            CompareTime(countries);
            ShowExtensions(countries);
            return 0;
        }

        static void ShowPair(string title, string[] query, string[] methods)
        {
            Console.WriteLine(title);
            Console.WriteLine("  LINQ: " + string.Join("; ", query));
            Console.WriteLine("  Методы: " + string.Join("; ", methods));
        }

        static void CompareTime(State[] countries)
        {
            int repeats = 10000;
            Queries.SelectMethods(countries);
            Queries.SelectLoop(countries);

            int linqCount = 0;
            var timer = Stopwatch.StartNew();
            for (int i = 0; i < repeats; i++)
                linqCount += Queries.SelectMethods(countries).Length;
            timer.Stop();
            double linqTime = timer.Elapsed.TotalMilliseconds;

            int loopCount = 0;
            timer.Restart();
            for (int i = 0; i < repeats; i++)
                loopCount += Queries.SelectLoop(countries).Length;
            timer.Stop();
            double loopTime = timer.Elapsed.TotalMilliseconds;

            Console.WriteLine($"Замер: {repeats} повторов, массив результата строится в обоих случаях.");
            Console.WriteLine($"  Методы: {linqTime:F3} мс, элементов: {linqCount}");
            Console.WriteLine($"  for:    {loopTime:F3} мс, элементов: {loopCount}");
            if (linqTime < loopTime)
                Console.WriteLine("В этом запуске LINQ быстрее; вывод зависит от данных и среды.");
            else if (loopTime < linqTime)
                Console.WriteLine("В этом запуске for быстрее; вывод зависит от данных и среды.");
            else
                Console.WriteLine("В этом запуске время одинаковое.");
        }

        static void ShowExtensions(IEnumerable<State> countries)
        {
            var collection = new MyNewCollection<State>("Государства");
            foreach (State state in countries)
                collection.Add(state);

            Console.WriteLine();
            Console.WriteLine("Часть 2. Методы расширения для MyNewCollection:");
            var selection = collection.SelectItems(state => state.Continent == "Азия");
            Console.WriteLine("  Страны Азии: " + string.Join("; ", selection.Select(state => state.Name)));
            Console.WriteLine($"  Суммарное население: {collection.CalculateTotal(state => state.Population):F0}");
            Console.WriteLine("  По убыванию населения: " +
                string.Join("; ", collection.SortItems(state => state.Population, true).Select(state => state.Name)));
            Console.WriteLine("  По возрастанию населения: " +
                string.Join("; ", collection.SortItems(state => state.Population, false).Select(state => state.Name)));

            foreach (var group in collection.GroupItems(state => state.Form))
                Console.WriteLine($"  {group.Key}: {group.Count()}");
        }
    }
}
