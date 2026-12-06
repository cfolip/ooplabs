using System;
using Lab05_06.Arrays;
using Lab05_06.Text;

namespace Lab05_06
{
    static class Program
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
                        MatrixTasks.ShowMenu(random);
                        break;
                    case 2:
                        JaggedTasks.ShowMenu(random);
                        break;
                    case 3:
                        StringTasks.ShowMenu();
                        break;
                }
            } while (choice != 0);
        }

        internal static int ReadMenu(string second, string fourth)
        {
            Console.WriteLine("\n1. Ввести вручную");
            Console.WriteLine("2. {0}", second);
            Console.WriteLine("3. Показать данные");
            Console.WriteLine("4. {0}", fourth);
            Console.WriteLine("0. Назад");
            return ReadInt("Выберите действие: ", 0, 4);
        }

        internal static int[] CreateRow(int length, Random random, bool fillRandomly = false)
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

        internal static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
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

        internal static void Print(int[,] matrix)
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

        internal static void Print(int[][] array)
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

        internal static void Print(string text)
        {
            if (text.Trim().Length == 0)
                Console.WriteLine("Строка пуста.");
            else
                Console.WriteLine("Исходная строка: {0}", text);
        }
    }
}
