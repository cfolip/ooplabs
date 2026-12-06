using System;

class Program
{
    const int MinInt = -2147483648;
    const int MaxInt = 2147483647;

    static void Main()
    {
        Console.WriteLine("Практическая работа № 1. Вариант 3.");
        RunFirstTask();
        RunSecondTask();
        RunThirdTask();
    }

    static void RunFirstTask()
    {
        Console.WriteLine("Задача 1");
        int n, m;
        bool isNValid = ReadInt("Введите n: ", out n);
        bool isMValid = ReadInt("Введите m: ", out m);
        if (isNValid && isMValid)
        {
            int difference;
            bool isComparisonTrue;
            if (Subtract(n, ref m, out difference))
                Console.WriteLine("m-- - n = {0}, m = {1}, n = {2}", difference, m, n);
            else
                Console.WriteLine("m-- - n: переполнение int.");

            if (CompareM(n, ref m, out isComparisonTrue))
                Console.WriteLine("m++ < n = {0}, m = {1}, n = {2}", isComparisonTrue, m, n);
            else
                Console.WriteLine("m++ < n: переполнение int.");

            if (CompareN(ref n, m, out isComparisonTrue))
                Console.WriteLine("n++ > m = {0}, m = {1}, n = {2}", isComparisonTrue, m, n);
            else
                Console.WriteLine("n++ > m: переполнение int.");
        }
        else
            Console.WriteLine("Ошибка: n и m должны быть целыми числами типа int.");

        double x, result;
        if (!ReadDouble("Введите x для функции: ", out x))
            Console.WriteLine("Ошибка: x должен быть вещественным числом.");
        else if (CalculateFunction(x, out result))
            Console.WriteLine("x^4 - cos(arcsin(x)) = {0}", result);
        else
            Console.WriteLine("Функцию нельзя вычислить: нужно -1 <= x <= 1.");
    }

    static void RunSecondTask()
    {
        Console.WriteLine("Задача 2");
        double x1, y1;
        bool isXValid = ReadDouble("Введите x1: ", out x1);
        bool isYValid = ReadDouble("Введите y1: ", out y1);
        if (isXValid && isYValid)
        {
            bool isInside = IsInside(x1, y1);
            Console.WriteLine("Точка принадлежит области: {0}", isInside);
        }
        else
            Console.WriteLine("Ошибка: координаты должны быть вещественными числами.");
    }

    static void RunThirdTask()
    {
        Console.WriteLine("Задача 3");
        float floatResult = CalculateFloat();
        double doubleResult = CalculateDouble();
        Console.WriteLine("a = 1000, b = 0.0001");
        Console.WriteLine("Результат float: {0}", floatResult);
        Console.WriteLine("Результат double: {0}", doubleResult);
    }

    static bool ReadInt(string prompt, out int value)
    {
        Console.Write(prompt);
        return Int32.TryParse(Console.ReadLine(), out value);
    }

    static bool ReadDouble(string prompt, out double value)
    {
        Console.Write(prompt);
        bool isValid = double.TryParse(Console.ReadLine(), out value);
        return isValid && value >= -double.MaxValue && value <= double.MaxValue;
    }

    static bool Subtract(int n, ref int m, out int result)
    {
        result = 0;
        long difference = (long)m - n;
        if (m == MinInt || difference < MinInt || difference > MaxInt)
            return false;

        result = m-- - n;
        return true;
    }

    static bool CompareM(int n, ref int m, out bool isLess)
    {
        isLess = false;
        if (m == MaxInt)
            return false;

        isLess = m++ < n;
        return true;
    }

    static bool CompareN(ref int n, int m, out bool isGreater)
    {
        isGreater = false;
        if (n == MaxInt)
            return false;

        isGreater = n++ > m;
        return true;
    }

    static bool CalculateFunction(double x, out double result)
    {
        result = 0;
        if (x >= -1 && x <= 1)
        {
            result = Math.Pow(x, 4) - Math.Cos(Math.Asin(x));
            return true;
        }
        return false;
    }

    static bool IsInside(double x1, double y1)
    {
        return Math.Abs(x1) + Math.Abs(y1) <= 2;
    }

    static float CalculateFloat()
    {
        float a = 1000f, b = 0.0001f;
        float cubeSum = (float)Math.Pow(a + b, 3);
        float cubeA = (float)Math.Pow(a, 3);
        float squareA = (float)Math.Pow(a, 2);
        float squareB = (float)Math.Pow(b, 2);
        float numerator = cubeSum - (cubeA + 3f * squareA * b);
        float denominator = 3f * a * squareB + squareB;
        return numerator / denominator;
    }

    static double CalculateDouble()
    {
        double a = 1000, b = 0.0001;
        double cubeSum = Math.Pow(a + b, 3);
        double cubeA = Math.Pow(a, 3);
        double squareA = Math.Pow(a, 2);
        double squareB = Math.Pow(b, 2);
        double numerator = cubeSum - (cubeA + 3 * squareA * b);
        double denominator = 3 * a * squareB + squareB;
        return numerator / denominator;
    }
}
