using System;

class Program
{
    static double FunctionValue(double x, double angle)
    {
        double denominator = 1 - 2 * x * Math.Cos(angle) + x * x;
        return x * Math.Sin(angle) / denominator;
    }

    static double SeriesTerm(double power, int number, double angle)
    {
        return power * Math.Sin(number * angle);
    }

    static void Main()
    {
        double a = 0.1, b = 0.8, eps = 0.0001;
        int k = 9, n = 40;
        double h = (b - a) / k;
        double angle = Math.PI / 4;

        Console.WriteLine("Вычисление функции. Вариант 28");

        for (int i = 0; i <= k; i++)
        {
            double x = a + i * h;
            double sn = 0;
            double power = x;

            for (int j = 1; j <= n; j++)
            {
                sn += SeriesTerm(power, j, angle);
                power *= x;
            }

            double se = 0;
            power = x;
            int m = 1;

            // power — степень x для первого ещё не учтённого члена.
            // power / (1 - x) — верхняя граница модуля остатка.
            while (power / (1 - x) >= eps)
            {
                se += SeriesTerm(power, m, angle);
                power *= x;
                m++;
            }

            double y = FunctionValue(x, angle);

            Console.WriteLine("X={0:F8} SN={1:F8} SE={2:F8} Y={3:F8}",
                x, sn, se, y);
        }
    }
}
