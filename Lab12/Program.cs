using System;
using System.Collections;
using OopModels;

namespace Lab12
{
    internal static class Program
    {
        private static State[] Examples()
        {
            return new State[]
            {
                new State("Астрия", "Европа", 800000),
                new Republic("Долина", "Европа", 2000000, "Иванов"),
                new Monarchy("Берег", "Азия", 1500000, "Александр"),
                new Kingdom("Вершина", "Европа", 1200000, "Георг", "Северная"),
                new Republic("Ельник", "Азия", 1800000, "Петров")
            };
        }

        private static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--self-test")
            {
                Test();
                return;
            }
            while (true)
            {
                Console.WriteLine("\nЛабораторная №12, вариант 3");
                Console.WriteLine("1. Двунаправленный список");
                Console.WriteLine("2. Бинарное дерево");
                Console.WriteLine("3. Хеш-таблица");
                Console.WriteLine("4. Коллекция MyCollection");
                Console.WriteLine("0. Выход");
                string command = Console.ReadLine();
                switch (command)
                {
                    case "1": ShowList(); break;
                    case "2": ShowTree(); break;
                    case "3": ShowHashTable(); break;
                    case "4": ShowCollection(); break;
                    case "0":
                    case null: return;
                    default: Console.WriteLine("Выберите пункт от 0 до 4."); break;
                }
            }
        }

        private static void ShowList()
        {
            MyCollection<State> list = new MyCollection<State>();
            list.Add(Examples());
            Console.WriteLine("Исходный список:");
            Print(list);
            Console.Write("После какого имени вставить? Enter — Берег: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
                name = "Берег";
            State item = new State("Жемчужина", "Азия", 1000000);
            if (!list.InsertAfter(state => state.Name == name, item))
                Console.WriteLine("Имя не найдено, список не изменился.");
            Console.WriteLine("Итоговый список:");
            Print(list);
            Console.WriteLine("Обратный проход:");
            Print(list.Reverse());
            list.Clear();
            Console.WriteLine("Размер после очистки: " + list.Length);
        }

        private static void ShowTree()
        {
            StateTree tree = new StateTree(Examples());
            Console.WriteLine("Идеально сбалансированное дерево:");
            tree.Print();
            Console.WriteLine("Число листьев: " + tree.CountLeaves());
            StateTree searchTree = tree.ToSearchTree();
            Console.WriteLine("Дерево поиска по названию:");
            searchTree.Print();
            tree.Clear();
            searchTree.Clear();
            Console.WriteLine("Оба дерева очищены.");
        }

        private static void ShowHashTable()
        {
            State[] items = Examples();
            StateHashTable table = new StateHashTable(3);
            table.Add(1, items[0]);
            table.Add(4, items[1]);
            table.Add(7, items[2]);
            table.Print();
            Console.WriteLine("Поиск ключа 4: " + table.Find(4));
            Console.WriteLine("Удаление ключа 4: " + table.Remove(4));
            Console.WriteLine("Повторный поиск ключа 4: " + (table.Find(4) == null ? "не найден" : "найден"));
            Console.WriteLine("Поиск ключа 7 за удалённой ячейкой: " + table.Find(7));
            Console.WriteLine("Добавление ключа 10 после удаления: " + table.Add(10, items[3]));
            Console.WriteLine("Добавление ключа 13 в полную таблицу: " + (table.Add(13, items[4]) ? "выполнено" : "таблица заполнена"));
            table.Print();
        }

        private static void ShowCollection()
        {
            State[] items = Examples();
            MyCollection<State> empty = new MyCollection<State>();
            MyCollection<State> list = new MyCollection<State>(3);
            Console.WriteLine("Пустая: " + empty.Length + "; начальная ёмкость: " + list.Capacity);
            list.Add(items[0]);
            list.Add(items[1], items[2], items[3], items[4]);
            Console.WriteLine("Перебор foreach:");
            Print(list);
            Console.WriteLine("Поиск Долины: " + list.Find(item => item.Name == "Долина"));

            MyCollection<State> copy = new MyCollection<State>(list);
            MyCollection<State> shallow = list.ShallowCopy();
            MyCollection<State> deep = list.DeepClone();
            Console.WriteLine("Копирующий конструктор, число элементов: " + copy.Length);
            Console.WriteLine("Поверхностная копия хранит ту же ссылку: " + object.ReferenceEquals(shallow[0], list[0]));
            Console.WriteLine("Глубокая копия хранит новый объект: " + !object.ReferenceEquals(deep[0], list[0]));

            Console.WriteLine("Удалён один элемент: " + list.Remove(items[0]));
            Console.WriteLine("Удалено из нескольких запрошенных: " + list.Remove(items[1], items[3]));
            list.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            Console.WriteLine("Остаток после сортировки по названию:");
            Print(list);
            list.Clear();
            Console.WriteLine("Коллекция очищена, размер: " + list.Length);
        }

        private static void Print(System.Collections.Generic.IEnumerable<State> items)
        {
            foreach (State item in items)
                Console.WriteLine(item);
        }

        private static void Assert(bool result, string name)
        {
            if (!result)
                throw new InvalidOperationException("Не пройдена проверка: " + name);
        }

        private static void Test()
        {
            State[] data = Examples();
            MyCollection<State> list = new MyCollection<State>(2);
            Assert(list.Capacity == 2 && list.Length == 0, "начальная ёмкость");
            list.Add(data[0], data[1], data[2]);
            Assert(list.InsertAfter(x => x.Name == data[1].Name, data[3]), "вставка после имени");
            Assert(!list.InsertAfter(x => x.Name == "Нет такой страны", data[4]), "нет искомого имени");
            Assert(list[2] == data[3] && list[3] == data[2], "связи после вставки");
            int index = list.Length - 1;
            foreach (State item in list.Reverse())
                Assert(object.ReferenceEquals(item, list[index--]), "обратные ссылки");
            Assert(index == -1, "длина обратного прохода");
            MyCollection<State> shallow = list.ShallowCopy();
            MyCollection<State> deep = list.DeepClone();
            Assert(object.ReferenceEquals(shallow[0], list[0])
                && !object.ReferenceEquals(deep[0], list[0])
                && deep[2].GetType() == list[2].GetType(), "копии");
            Assert(!list.RemoveAt(-1) && !list.RemoveAt(list.Count), "индекс удаления вне списка");
            Assert(list.Remove(data[0], data[3]) == 2 && list.Length == 2 && shallow.Length == 4, "удаление нескольких");
            list.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            Assert(list[0].Name == "Берег", "сортировка");
            State[] copied = new State[3];
            ((ICollection)list).CopyTo(copied, 1);
            Assert(copied[0] == null && copied[1] == list[0] && copied[2] == list[1], "копирование в массив");
            IEnumerator enumerator = ((IEnumerable)list).GetEnumerator();
            Assert(enumerator.MoveNext() && enumerator.Current == list[0], "перечислитель");
            enumerator.Reset();
            Assert(enumerator.MoveNext() && enumerator.Current == list[0], "сброс перечислителя");
            list.Clear();
            Assert(list.Length == 0 && list.Capacity == 0 && !list.GetEnumerator().MoveNext(), "очистка списка");

            StateTree tree = new StateTree(data);
            Assert(tree.CountLeaves() == 2, "листья идеально сбалансированного дерева");
            StateTree searchTree = tree.ToSearchTree();
            foreach (State item in data)
                Assert(searchTree.FindInSearchTree(item.Name) == item, "поиск узлов дерева");
            Assert(searchTree.FindInSearchTree("Нет такой страны") == null, "отсутствующий узел");
            tree.Clear();
            Assert(tree.CountLeaves() == 0, "очистка дерева");

            StateHashTable table = new StateHashTable(3);
            Assert(table.Add(1, data[0]) && table.Add(4, data[1]) && table.Add(7, data[2]), "коллизии и заполнение");
            Assert(!table.Add(10, data[3]) && table.Find(4) == data[1], "переполнение и поиск");
            Assert(table.Remove(4) && table.Find(4) == null && table.Find(7) == data[2], "метка удаления");
            Assert(!table.Remove(4) && table.Add(-2, data[3]) && table.Find(-2) == data[3], "повторное использование ячейки");
            Assert(!table.Add(-2, data[4]), "дубликат ключа");
            Console.WriteLine("Все проверки лабораторной №12 пройдены.");
        }
    }
}
