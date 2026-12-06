using System;

namespace Lab05_06.Arrays
{
    static class MatrixTasks
    {
        internal static void ShowMenu(Random random)
        {
            int[,] matrix = new int[0, 0];
            int choice;
            do
            {
                choice = Program.ReadMenu("Заполнить случайно", "Добавить строку в конец");
                switch (choice)
                {
                    case 1:
                    case 2:
                        matrix = CreateMatrix(random, choice == 2);
                        Program.Print(matrix);
                        break;
                    case 3:
                        Program.Print(matrix);
                        break;
                    case 4:
                        if (matrix.Length == 0)
                        {
                            Console.WriteLine("Сначала создайте матрицу.");
                            break;
                        }

                        int[] row = Program.CreateRow(matrix.GetLength(1), random);
                        matrix = AppendRow(matrix, row);
                        Program.Print(matrix);
                        break;
                }
            } while (choice != 0);
        }

        static int[,] CreateMatrix(Random random, bool fillRandomly)
        {
            int rows = Program.ReadInt("Количество строк (1–20): ", 1, 20);
            int columns = Program.ReadInt("Количество столбцов (1–20): ", 1, 20);
            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                if (!fillRandomly)
                    Console.WriteLine("Строка {0}:", i + 1);
                int[] row = Program.CreateRow(columns, random, fillRandomly);
                for (int j = 0; j < columns; j++)
                    matrix[i, j] = row[j];
            }
            return matrix;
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
    }
}
