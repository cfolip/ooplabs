using System;

internal static class SelfTests
{
    public static int Run()
    {
        try
        {
            int moneyBefore = Money.CreatedCount;
            Money m = new Money(3, 99);
            Money zero = new Money();
            Check(Money.CreatedCount == moneyBefore + 2, "Счётчик Money");
            Expect(m.SubtractKopeks(120), 2, 79, "Метод класса");
            Expect(Money.SubtractKopeks(m, 120), 2, 79, "Статический метод");
            Expect(m.SubtractKopeks(500), 0, 0, "Ограничение снизу");
            Expect(m, 3, 99, "Исходное значение не изменилось");
            Expect(++m, 4, 0, "Перенос из копеек в рубли");
            Expect(--m, 3, 99, "Заём из рублей");
            Expect(--zero, 0, 0, "Декремент нуля");
            bool nonzero = m;
            bool isZero = zero;
            Check((int)m == 3 && nonzero && !isZero, "Приведения");
            Expect(m - 2, 4, 1, "Вариант Money - int");
            Expect(2 - m, 4, 1, "Вариант int - Money");
            Expect(m - new Money(1, 10), 2, 89, "Разность сумм");
            Expect(new Money(1, 10) - m, 0, 0, "Отрицательная разность");

            int arrayBefore = MoneyArray.CreatedCount;
            MoneyArray empty = new MoneyArray();
            MoneyArray random = new MoneyArray(12, new Random(42));
            MoneyArray input = new MoneyArray(new Money[] { m, new Money(1, 0) });
            Check(empty.Length == 0 && random.Length == 12 && input.Length == 2,
                "Три конструктора коллекции");
            Check(MoneyArray.CreatedCount == arrayBefore + 3, "Счётчик MoneyArray");
            for (int i = 0; i < random.Length; i++)
                Check(random[i].Rubles >= 0 && random[i].Rubles <= 100 &&
                    random[i].Kopeks >= 0 && random[i].Kopeks <= 99, "Случайные суммы");
            Expect(Program.Average(input), 2, 49, "Среднее, дробная копейка отбрасывается");
            input[0] = new Money(1, 10);
            Expect(input[0], 1, 10, "Запись через индексатор");
            ExpectError(delegate { Money bad = input[2]; }, "Чтение за пределами");
            ExpectError(delegate { input[-1] = m; }, "Запись за пределами");
            ExpectError(delegate { Program.Average(empty); }, "Среднее пустого массива");
            ExpectError(delegate { new Money(0, 100); }, "Неверные копейки");
            ExpectError(delegate { new Money(-1, 0); }, "Отрицательные рубли");
            ExpectError(delegate { m.SubtractKopeks(-1); }, "Отрицательный аргумент метода");
            ExpectError(delegate { Money large = new Money(int.MaxValue, 99); large++; },
                "Слишком большая сумма");
            Console.WriteLine("Все проверки лабораторной №9 прошли.");
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine("Проверка не пройдена: " + error.Message);
            return 1;
        }
    }

    private static void Expect(Money value, int rubles, int kopeks, string title)
    {
        Check(value.Rubles == rubles && value.Kopeks == kopeks, title);
    }

    private static void Check(bool correct, string title)
    {
        if (!correct)
            throw new InvalidOperationException(title);
    }

    private static void ExpectError(Action check, string title)
    {
        try { check(); }
        catch (ArgumentException) { return; }
        throw new InvalidOperationException(title);
    }
}
