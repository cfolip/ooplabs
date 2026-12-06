using System;
using System.IO;
using OopModels;

static class Tests
{
    static void Check(bool ok, string name)
    {
        if (!ok)
            throw new Exception("Тест не пройден: " + name);
        Console.WriteLine("OK: " + name);
    }

    public static void Run()
    {
        State a = new Republic("Альфа", "Европа", 10000, "Анна");
        State b = new Kingdom("Бета", "Европа", 20000, "Борис", "Бета");
        State c = new Monarchy("Гамма", "Азия", 30000, "Виктор");
        State d = new State("Дельта", "Африка", 40000);
        State[] list = { d, b, c, a };
        Check(StateQueries.CountRepublics(list) == 1, "запрос с is");
        Check(StateQueries.MonarchsIn(list, "европа") == "Борис"
            && StateQueries.MonarchsIn(list, "Океания") == "", "запрос с as: есть и нет совпадений");
        Check(StateQueries.KingdomPopulation(list) == 20000, "точный тип через typeof");
        Array.Sort(list);
        Check(list[0] == a && list[1] == b && list[2] == c, "сортировка по имени");
        ByPopulation comparer = new ByPopulation();
        Array.Sort(list, comparer);
        Check(list[0] == a && list[3] == d, "сортировка по населению");
        Check(Array.BinarySearch(list, b.Clone(), comparer) == 1
            && Array.BinarySearch(list, new State("Новая", "Азия", 5), comparer) < 0,
            "бинарный поиск по содержимому");
        b.Note.Text = "Начало";
        State copy = (State)b.Clone();
        State shallow = b.ShallowCopy();
        Check(b.Equals(copy) && copy.GetType() == typeof(Kingdom) && !ReferenceEquals(b, copy)
            && copy.GetHashCode() == b.GetHashCode(), "глубокая копия сохраняет поля и тип");
        shallow.Note.Text = "Новое";
        Check(b.Note.Text == "Новое" && copy.Note.Text == "Начало", "различие двух копий");
        Check(!b.Equals(new Kingdom("Бета", "Европа", 20000, "Борис", "Другая")),
            "учёт полей наследника в Equals");
        TextReader oldInput = Console.In;
        try
        {
            Console.SetIn(new StringReader("Имя\nАзия\n-1\n321\n25\nГлава\n123456\n"));
            Republic republic = new Republic();
            republic.Init();
            Passport passport = new Passport();
            passport.Init();
            Check(republic.Name == "Имя" && republic.Population == 321 && republic.Area == 25
                && republic.President == "Глава" && passport.Number == "123456", "Init и повтор ввода");
        }
        finally
        {
            Console.SetIn(oldInput);
        }
        bool blocked = false;
        try { d.Population = -1; }
        catch (ArgumentOutOfRangeException) { blocked = true; }
        Check(blocked, "ограничение свойства");
        Check(new State().Population == 0, "граничное значение населения");
    }
}
