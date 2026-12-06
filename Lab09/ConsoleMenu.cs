using System;

internal static class ConsoleMenu
{
    public static void Run()
    {
        Random random = new Random();
        try
        {
            int choice;
            do
            {
                Console.WriteLine("\nПрактическая работа №9. Вариант 13.");
                Console.WriteLine("1. Класс Money и методы");
                Console.WriteLine("2. Перегруженные операции");
                Console.WriteLine("3. Создать и обработать массив сумм");
                Console.WriteLine("4. Счётчики созданных объектов");
                Console.WriteLine("0. Выход");
                choice = ReadInt("Выбор: ", 0, 4);
                switch (choice)
                {
                    case 1: ShowMethods(); break;
                    case 2:
                        try { ShowOperators(); }
                        catch (ArgumentException error) when (!(error is ArgumentNullException)) { Console.WriteLine("Ошибка: " + error.Message); }
                        break;
                    case 3: ShowCollection(random); break;
                    case 4: PrintCounts(); break;
                }
            } while (choice != 0);
        }
        catch (ArgumentNullException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    private static void ShowMethods()
    {
        Money zero = new Money();
        Money money = ReadMoney("Исходная сумма");
        int amount = ReadInt("Сколько копеек вычесть: ", 0, int.MaxValue);
        Console.WriteLine("Пустой конструктор: " + zero);
        Console.WriteLine("Исходная сумма: " + money);
        Console.WriteLine("Метод класса: " + money.SubtractKopeks(amount));
        Console.WriteLine("Статический метод: " +
            Money.SubtractKopeks(money, amount));
        PrintCounts();
    }

    private static void ShowOperators()
    {
        Money m = ReadMoney("Первая сумма (m)");
        int amount = ReadInt("Целое число копеек: ", 0, int.MaxValue);
        Money other = ReadMoney("Вторая сумма");
        Money increased = m;
        Console.WriteLine("Исходная сумма: " + m);
        Console.WriteLine("++: " + (++increased));
        Console.WriteLine("--: " + (--increased));
        Console.WriteLine("(int)m: " + (int)m);
        bool nonzero = m;
        bool zero = new Money();
        Console.WriteLine("bool для ненулевой и нулевой сумм: {0}, {1}", nonzero, zero);
        Console.WriteLine("m - {0} (копейки прибавляются по условию): {1}", amount, m - amount);
        Console.WriteLine("{0} - m (копейки прибавляются по условию): {1}", amount, amount - m);
        Console.WriteLine("Первая сумма минус вторая: " + (m - other));
        Console.WriteLine("Вторая сумма минус первая: " + (other - m));
    }

    private static void ShowCollection(Random random)
    {
        Console.WriteLine("1. Пустой массив  2. Случайный массив  3. Ручной ввод");
        int choice = ReadInt("Способ заполнения: ", 1, 3);
        MoneyArray values;
        if (choice == 1)
            values = new MoneyArray();
        else
        {
            int size = ReadInt("Количество элементов (0–100): ", 0, 100);
            if (choice == 2)
                values = new MoneyArray(size, random);
            else
            {
                Money[] input = new Money[size];
                for (int i = 0; i < size; i++)
                    input[i] = ReadMoney("Сумма №" + (i + 1));
                values = new MoneyArray(input);
            }
        }
        values.Print();
        if (values.Length > 0)
            Console.WriteLine("Среднее арифметическое: " + Program.Average(values));
        else
            Console.WriteLine("У пустого массива нет среднего.");
        PrintCounts();
    }

    public static void PrintArray(MoneyArray values)
    {
        if (values.Length == 0)
            Console.WriteLine("Массив пуст.");
        for (int i = 0; i < values.Length; i++)
            Console.WriteLine("{0}: {1}", i + 1, values[i]);
    }

    private static void PrintCounts()
    {
        Console.WriteLine("Создано объектов Money: " + Money.CreatedCount);
        Console.WriteLine("Создано объектов MoneyArray: " + MoneyArray.CreatedCount);
    }

    private static Money ReadMoney(string title)
    {
        Console.WriteLine(title + ":");
        int rubles = ReadInt("Рубли: ", 0, int.MaxValue);
        int kopeks = ReadInt("Копейки (0–99): ", 0, 99);
        return new Money(rubles, kopeks);
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
                throw new ArgumentNullException("input");
            if (int.TryParse(input, out value) && value >= min && value <= max)
                return value;
            Console.WriteLine("Введите целое число от {0} до {1}.", min, max);
        }
    }
}
