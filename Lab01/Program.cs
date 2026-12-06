using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Практическая работа №1. Вариант 3.");
        IntegerExpressions();
        FunctionValue();
        CheckPoint();
        ComparePrecision();
    }

    static void IntegerExpressions()
    {
        Console.WriteLine("\nЗадача 1. Выражения с m и n");
        int n, m;
        Console.Write("Введите n: ");
        bool validN = int.TryParse(Console.ReadLine(), out n);
        Console.Write("Введите m: ");
        bool validM = int.TryParse(Console.ReadLine(), out m);

        if (!validN || !validM)
        {
            Console.WriteLine("Ошибка: n и m должны быть целыми числами типа int.");
            return;
        }

        long difference = (long)m - n;
        if (m == int.MinValue || difference < int.MinValue || difference > int.MaxValue)
            Console.WriteLine("m-- - n: переполнение int.");
        else
        {
            int result = m-- - n;
            Console.WriteLine("m-- - n = {0}, m = {1}, n = {2}", result, m, n);
        }

        if (m == int.MaxValue)
            Console.WriteLine("m++ < n: переполнение int.");
        else
        {
            bool result = m++ < n;
            Console.WriteLine("m++ < n = {0}, m = {1}, n = {2}", result, m, n);
        }

        if (n == int.MaxValue)
            Console.WriteLine("n++ > m: переполнение int.");
        else
        {
            bool result = n++ > m;
            Console.WriteLine("n++ > m = {0}, m = {1}, n = {2}", result, m, n);
        }
    }

    static void FunctionValue()
    {
        Console.WriteLine("\nЗадача 1. Значение функции");
        double x;
        Console.Write("Введите x: ");
        if (!double.TryParse(Console.ReadLine(), out x))
            Console.WriteLine("Ошибка: x должен быть вещественным числом.");
        else if (x >= -1 && x <= 1)
        {
            double y = Math.Pow(x, 4) - Math.Cos(Math.Asin(x));
            Console.WriteLine("x^4 - cos(arcsin(x)) = {0}", y);
        }
        else
            Console.WriteLine("Функцию нельзя вычислить: нужно -1 <= x <= 1.");
    }

    static void CheckPoint()
    {
        Console.WriteLine("\nЗадача 2. Принадлежность точки области");
        double x1, y1;
        Console.Write("Введите x1: ");
        bool validX = double.TryParse(Console.ReadLine(), out x1);
        Console.Write("Введите y1: ");
        bool validY = double.TryParse(Console.ReadLine(), out y1);

        if (validX && validY && x1 >= -double.MaxValue && x1 <= double.MaxValue
            && y1 >= -double.MaxValue && y1 <= double.MaxValue)
        {
            bool inside = Math.Abs(x1) + Math.Abs(y1) <= 2;
            Console.WriteLine("Точка принадлежит области: {0}", inside);
        }
        else
            Console.WriteLine("Ошибка: координаты должны быть вещественными числами.");
    }

    static void ComparePrecision()
    {
        Console.WriteLine("\nЗадача 3. Сравнение float и double");
        Console.WriteLine("a = 1000, b = 0.0001");

        float af = 1000f, bf = 0.0001f;
        float sumCube = (float)Math.Pow(af + bf, 3);
        float aCube = (float)Math.Pow(af, 3);
        float aSquare = (float)Math.Pow(af, 2);
        float bSquare = (float)Math.Pow(bf, 2);
        float numerator = sumCube - (aCube + 3f * aSquare * bf);
        float denominator = 3f * af * bSquare + bSquare;
        Console.WriteLine("Результат float: {0}", numerator / denominator);

        double a = 1000, b = 0.0001;
        double cube = Math.Pow(a + b, 3);
        double cubeA = Math.Pow(a, 3);
        double squareA = Math.Pow(a, 2);
        double squareB = Math.Pow(b, 2);
        double numeratorDouble = cube - (cubeA + 3 * squareA * b);
        double denominatorDouble = 3 * a * squareB + squareB;
        Console.WriteLine("Результат double: {0}", numeratorDouble / denominatorDouble);
    }
}
