using System;
using OopModels;

namespace Lab13
{
    internal static class Program
    {
        private static State RandomState()
        {
            State state = new Republic();
            state.RandomInit();
            return state;
        }

        private static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--self-test")
            {
                Test();
                return;
            }

            MyNewCollection<State> first = new MyNewCollection<State>("Первая", RandomState);
            MyNewCollection<State> second = new MyNewCollection<State>("Вторая", RandomState);
            Journal firstJournal = new Journal();
            Journal secondJournal = new Journal();

            first.CollectionCountChanged += firstJournal.Record;
            first.CollectionReferenceChanged += firstJournal.Record;
            first.CollectionReferenceChanged += secondJournal.Record;
            second.CollectionReferenceChanged += secondJournal.Record;

            first.AddDefaults();
            first.Add(new object[]
            {
                new Republic("Долина", "Европа", 2000000, "Иванов"),
                new Monarchy("Берег", "Азия", 1500000, "Александр")
            });
            second.AddDefaults(2);
            first.Remove(0);
            second.Remove(0);
            first[0] = new Kingdom("Вершина", "Европа", 1200000, "Георг", "Северная");
            second[0] = new State("Ельник", "Азия", 1800000);
            first.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));

            Console.WriteLine("Первая коллекция после сортировки по названию:");
            Print(first);
            Console.WriteLine("Вторая коллекция:");
            Print(second);

            Console.WriteLine("\nЖурнал №1 (все события первой коллекции):");
            Console.WriteLine(firstJournal);
            Console.WriteLine("\nЖурнал №2 (замены в обеих коллекциях):");
            Console.WriteLine(secondJournal);
        }

        private static void Print(MyNewCollection<State> collection)
        {
            foreach (State state in collection)
                Console.WriteLine(state);
            Console.WriteLine("Число элементов: " + collection.Length);
        }

        private static void Assert(bool result, string description)
        {
            if (!result)
                throw new InvalidOperationException("Не пройдена проверка: " + description);
        }

        private static void Test()
        {
            State item = new State("Долина", "Европа", 10);
            State item2 = new State("Берег", "Азия", 20);
            State replacement = new State("Вершина", "Европа", 30);
            MyNewCollection<State> first = new MyNewCollection<State>("Первая", () => item);
            MyNewCollection<State> second = new MyNewCollection<State>("Вторая");
            Journal a = new Journal();
            Journal b = new Journal();

            first.CollectionCountChanged += a.Record;
            first.CollectionReferenceChanged += a.Record;
            first.CollectionReferenceChanged += b.Record;
            second.CollectionReferenceChanged += b.Record;

            first.AddDefaults();
            first.Add(new object[] { item2, item2 });
            Assert(first.Length == 3 && a.Entries.Length == 3 && b.Entries.Length == 0, "события добавления");
            Assert(!first.Remove(3) && a.Entries.Length == 3, "неверный индекс не создаёт событие");
            Assert(first.Remove(0) && a.Entries[3].Change == "удаление" &&
                   a.Entries[3].ObjectData.Contains("Долина"), "событие удаления со старым объектом");
            first[0] = replacement;
            Assert(a.Entries[4].ObjectData.Contains("Вершина") && b.Entries[0].Change == "замена",
                   "событие замены с новым объектом");
            first[0] = replacement;
            Assert(a.Entries.Length == 5, "та же ссылка не является заменой");
            second.Add(item, item2);
            Assert(second.Remove(0) && a.Entries.Length == 5 && b.Entries.Length == 1, "вторая коллекция не подписана на изменение числа");
            second[0] = item;
            Assert(b.Entries.Length == 2 && b.Entries[1].CollectionName == "Вторая", "замена во второй коллекции");
            first.Sort((left, right) => string.CompareOrdinal(left.Name, right.Name));
            Assert(first[0] == item2 && first[1] == replacement, "сортировка по имени");
            first.Clear();
            Assert(first.Length == 0 && a.Entries.Length == 7, "очистка и события удаления");
            Console.WriteLine("Все проверки лабораторной №13 пройдены.");
        }
    }
}
