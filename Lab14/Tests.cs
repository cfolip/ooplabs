using System;
using System.Collections.Generic;
using System.Linq;
using Lab13;
using OopModels;

namespace Lab14
{
    static class Tests
    {
        public static int Run(State[] data, Dictionary<string, string> capitals)
        {
            int passed = 0;
            Compare(Queries.SelectQuery(data), Queries.SelectMethods(data), 7, "Where", ref passed);
            Compare(Queries.SelectQuery(data), Queries.SelectLoop(data), 7, "for", ref passed);
            Compare(Queries.UnionQuery(data), Queries.UnionMethods(data), 8, "Union", ref passed);
            Compare(Queries.ExceptQuery(data), Queries.ExceptMethods(data), 1, "Except", ref passed);
            Compare(Queries.IntersectQuery(data), Queries.IntersectMethods(data), 2, "Intersect", ref passed);
            Check(Queries.SumQuery(data) == Queries.SumMethods(data) &&
                  Queries.SumQuery(data) == 1801900000L, "Sum", ref passed);
            Check(Queries.MaxQuery(data) == Queries.MaxMethods(data) &&
                  Queries.MaxQuery(data) == 1430000000, "Max", ref passed);
            Check(Queries.MinQuery(data) == Queries.MinMethods(data) &&
                  Queries.MinQuery(data) == 5500000, "Min", ref passed);
            Check(Queries.AverageQuery(data) == Queries.AverageMethods(data) &&
                  Queries.AverageQuery(data) == 225237500, "Average", ref passed);
            Compare(Queries.GroupQuery(data), Queries.GroupMethods(data), 3, "GroupBy", ref passed);
            Compare(Queries.DensityQuery(data), Queries.DensityMethods(data), 8, "Let", ref passed);
            Compare(Queries.JoinQuery(data, capitals), Queries.JoinMethods(data, capitals), 7, "Join", ref passed);
            Check(!Queries.JoinQuery(data, capitals).Any(row => row.Contains("Марокко") || row.Contains("Мексика")),
                "Join: только совпавшие ключи", ref passed);

            var collection = new MyNewCollection<State>("Тест");
            foreach (State state in data)
                collection.Add(state);
            Check(collection.SelectItems(state => state.Continent == "Азия").Count() == 3,
                "расширение: выборка", ref passed);
            Check(collection.CalculateTotal(state => state.Population) == 1801900000L,
                "расширение: агрегация", ref passed);
            Check(collection.SortItems(state => state.Population, true).First().Name == "Индия" &&
                  collection.SortItems(state => state.Population, false).First().Name == "Норвегия",
                "расширение: сортировка в обе стороны", ref passed);
            Check(collection.GroupItems(state => state.Form).Count() == 3,
                "расширение: группировка", ref passed);

            var empty = new MyNewCollection<State>("Пустая");
            Check(!empty.SelectItems(state => true).Any() && empty.CalculateTotal(state => state.Population) == 0 &&
                  !empty.SortItems(state => state.Population, true).Any() &&
                  !empty.GroupItems(state => state.Form).Any(), "расширения: пустая коллекция", ref passed);

            Console.WriteLine($"Проверок пройдено: {passed}/18");
            return passed == 18 ? 0 : 1;
        }

        static void Compare(string[] query, string[] methods, int expectedCount,
            string label, ref int passed)
        {
            Check(query.Length == expectedCount && query.SequenceEqual(methods), label, ref passed);
        }

        static void Check(bool condition, string label, ref int passed)
        {
            Console.WriteLine((condition ? "OK: " : "ОШИБКА: ") + label);
            if (condition)
                passed++;
        }
    }
}
