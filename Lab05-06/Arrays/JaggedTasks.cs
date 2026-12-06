using System;

namespace Lab05_06.Arrays
{
    static class JaggedTasks
    {
        internal static void ShowMenu(Random random)
        {
            int[][] array = new int[0][];
            int choice;
            do
            {
                choice = Program.ReadMenu("Заполнить случайно", "Удалить все строки с нулями");
                switch (choice)
                {
                    case 1:
                    case 2:
                        array = CreateJagged(random, choice == 2);
                        Program.Print(array);
                        break;
                    case 3:
                        Program.Print(array);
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
                        Program.Print(array);
                        break;
                }
            } while (choice != 0);
        }

        static int[][] CreateJagged(Random random, bool fillRandomly)
        {
            int rows = Program.ReadInt("Количество строк (1–20): ", 1, 20);
            int[][] array = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                int length;
                if (fillRandomly)
                    length = random.Next(1, 6);
                else
                    length = Program.ReadInt("Длина строки " + (i + 1) + " (0–20): ", 0, 20);

                array[i] = Program.CreateRow(length, random, fillRandomly);
            }
            return array;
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
    }
}
