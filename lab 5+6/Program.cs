using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            RunMenu();
        }
        catch (ArgumentNullException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    static void RunMenu()
    {
        Random random = new Random();
        Console.WriteLine("Практическая работа №5 (+6). Вариант 3.");
        int choice;
        do
        {
            Console.WriteLine("\n1. Двумерный массив");
            Console.WriteLine("2. Рваный массив");
            Console.WriteLine("3. Строки");
            Console.WriteLine("0. Выход");
            choice = ReadInt("Выберите раздел: ", 0, 3);
            switch (choice)
            {
                case 1:
                    MatrixMenu(random);
                    break;
                case 2:
                    JaggedMenu(random);
                    break;
                case 3:
                    TextMenu();
                    break;
            }
        } while (choice != 0);
    }

    static void MatrixMenu(Random random)
    {
        int[,] matrix = new int[0, 0];
        int choice;
        do
        {
            choice = ReadMenu("Заполнить случайно", "Добавить строку в конец");
            switch (choice)
            {
                case 1:
                case 2:
                    matrix = CreateMatrix(random, choice == 2);
                    Print(matrix);
                    break;
                case 3:
                    Print(matrix);
                    break;
                case 4:
                    if (matrix.Length == 0)
                    {
                        Console.WriteLine("Сначала создайте матрицу.");
                        break;
                    }

                    int[] row = CreateRow(matrix.GetLength(1), random);
                    matrix = AppendRow(matrix, row);
                    Print(matrix);
                    break;
            }
        } while (choice != 0);
    }

    static void JaggedMenu(Random random)
    {
        int[][] array = new int[0][];
        int choice;
        do
        {
            choice = ReadMenu("Заполнить случайно", "Удалить все строки с нулями");
            switch (choice)
            {
                case 1:
                case 2:
                    array = CreateJagged(random, choice == 2);
                    Print(array);
                    break;
                case 3:
                    Print(array);
                    break;
                case 4:
                    if (array.Length == 0)
                    {
                        Console.WriteLine("Массив пуст. Удалять нечего.");
                        break;
                    }

                    int removed;
                    array = RemoveZeroRows(array, out removed);
                    Console.WriteLine("Удалено строк: {0}", removed);
                    Print(array);
                    break;
            }
        } while (choice != 0);
    }

    static void TextMenu()
    {
        string text = "";
        string[] examples =
        {
            "static void PrintUpper string info12346: WriteLine ToUpper info, 1234info.",
            "int _name; alpha123, gamma456! 9bad?",
            "123, 77; static void."
        };

        int choice;
        do
        {
            choice = ReadMenu("Выбрать готовую строку",
                "Найти самые длинные идентификаторы");
            switch (choice)
            {
                case 1:
                    Console.Write("Введите строку: ");
                    text = Console.ReadLine();
                    if (text == null)
                        return;
                    Print(text);
                    break;
                case 2:
                    for (int i = 0; i < examples.Length; i++)
                        Console.WriteLine("{0}. {1}", i + 1, examples[i]);
                    int number = ReadInt("Номер примера: ", 1, examples.Length);
                    text = examples[number - 1];
                    Print(text);
                    break;
                case 3:
                    Print(text);
                    break;
                case 4:
                    if (text.Trim().Length == 0)
                        Print(text);
                    else if (!Regex.IsMatch(text.Trim(), @"\A([^.!?]+[.!?])+\z"))
                        Console.WriteLine(
                            "Каждое предложение должно заканчиваться знаком . ! или ?");
                    else
                    {
                        string result = FindLongestIdentifiers(text);
                        if (result.Length == 0)
                            Console.WriteLine("Идентификаторы не найдены.");
                        else
                            Console.WriteLine("Самые длинные идентификаторы: {0}",
                                result);
                    }
                    break;
            }
        } while (choice != 0);
    }

    static int ReadMenu(string second, string fourth)
    {
        Console.WriteLine("\n1. Ввести вручную");
        Console.WriteLine("2. {0}", second);
        Console.WriteLine("3. Показать данные");
        Console.WriteLine("4. {0}", fourth);
        Console.WriteLine("0. Назад");
        return ReadInt("Выберите действие: ", 0, 4);
    }

    static int[,] CreateMatrix(Random random, bool fillRandomly)
    {
        int rows = ReadInt("Количество строк (1–20): ", 1, 20);
        int columns = ReadInt("Количество столбцов (1–20): ", 1, 20);
        int[,] matrix = new int[rows, columns];

        for (int i = 0; i < rows; i++)
        {
            if (!fillRandomly)
                Console.WriteLine("Строка {0}:", i + 1);
            int[] row = CreateRow(columns, random, fillRandomly);
            for (int j = 0; j < columns; j++)
                matrix[i, j] = row[j];
        }
        return matrix;
    }

    static int[][] CreateJagged(Random random, bool fillRandomly)
    {
        int rows = ReadInt("Количество строк (1–20): ", 1, 20);
        int[][] array = new int[rows][];

        for (int i = 0; i < rows; i++)
        {
            int length;
            if (fillRandomly)
                length = random.Next(1, 6);
            else
                length = ReadInt("Длина строки " + (i + 1) + " (0–20): ", 0, 20);

            array[i] = CreateRow(length, random, fillRandomly);
        }
        return array;
    }

    static int[] CreateRow(int length, Random random, bool fillRandomly = false)
    {
        int[] row = new int[length];
        for (int i = 0; i < row.Length; i++)
        {
            if (fillRandomly)
                row[i] = random.Next(-3, 4);
            else
                row[i] = ReadInt("Элемент " + (i + 1) + ": ");
        }
        return row;
    }

    static int[,] AppendRow(int[,] matrix, params int[] row)
    {
        int rows = matrix.GetLength(0);
        int columns = matrix.GetLength(1);
        int[,] result = new int[rows + 1, columns];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < columns; j++)
                result[i, j] = matrix[i, j];

        for (int j = 0; j < columns; j++)
            result[rows, j] = row[j];

        return result;
    }

    static int[][] RemoveZeroRows(int[][] array, out int removed)
    {
        removed = 0;
        for (int i = 0; i < array.Length; i++)
            if (Array.IndexOf(array[i], 0) >= 0)
                removed++;

        int[][] result = new int[array.Length - removed][];
        int next = 0;
        for (int i = 0; i < array.Length; i++)
            if (Array.IndexOf(array[i], 0) < 0)
            {
                result[next] = array[i];
                next++;
            }
        return result;
    }

    static string FindLongestIdentifiers(string text)
    {
        char[] separators = { ' ', '\t', ',', ';', ':', '.', '!', '?' };
        string[] words = text.Split(separators);
        string[] keywords = (
            "abstract as base bool break byte case catch char checked class " +
            "const continue decimal default delegate do double else enum event " +
            "explicit extern false finally fixed float for foreach goto if " +
            "implicit in int interface internal is lock long namespace new null " +
            "object operator out override params private protected public " +
            "readonly ref return sbyte sealed short sizeof stackalloc static " +
            "string struct switch this throw true try typeof uint ulong " +
            "unchecked unsafe ushort using virtual void volatile while").Split(' ');

        int longest = 0;
        int count = 0;
        string[] names = new string[words.Length];

        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i];
            if (!Regex.IsMatch(word, @"\A[\p{L}_][\p{L}\p{Nd}]*\z") ||
                Array.IndexOf(keywords, word) >= 0)
                continue;

            if (word.Length > longest)
            {
                longest = word.Length;
                count = 0;
            }

            if (word.Length == longest && Array.IndexOf(names, word, 0, count) < 0)
            {
                names[count] = word;
                count++;
            }
        }

        return string.Join(", ", names, 0, count);
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            try
            {
                int value = int.Parse(Console.ReadLine());
                if (value >= min && value <= max)
                    return value;
                Console.WriteLine("Введите число от {0} до {1}.", min, max);
            }
            catch (FormatException)
            {
                Console.WriteLine("Нужно ввести целое число.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Число не помещается в тип int.");
            }
        }
    }

    static void Print(int[,] matrix)
    {
        if (matrix.Length == 0)
            Console.WriteLine("Матрица пуста.");
        else
        {
            Console.WriteLine("Двумерный массив:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                    Console.Write("{0} ", matrix[i, j]);
                Console.WriteLine();
            }
        }
    }

    static void Print(int[][] array)
    {
        if (array.Length == 0)
            Console.WriteLine("Массив пуст.");
        else
        {
            Console.WriteLine("Рваный массив:");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write("{0}: ", i + 1);
                if (array[i].Length == 0)
                    Console.Write("(пустая строка)");
                else
                    for (int j = 0; j < array[i].Length; j++)
                        Console.Write("{0} ", array[i][j]);
                Console.WriteLine();
            }
        }
    }

    static void Print(string text)
    {
        if (text.Trim().Length == 0)
            Console.WriteLine("Строка пуста.");
        else
            Console.WriteLine("Исходная строка: {0}", text);
    }
}
