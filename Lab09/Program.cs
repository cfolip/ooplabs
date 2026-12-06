using System;

internal class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--test")
            return SelfTests.Run();
        ConsoleMenu.Run();
        return 0;
    }

    public static Money Average(MoneyArray values)
    {
        if (values.Length == 0)
            throw new ArgumentException("У пустого массива нет среднего.");
        decimal sum = 0;
        for (int i = 0; i < values.Length; i++)
            sum += values[i].TotalKopeks();
        return Money.FromKopeks((long)(sum / values.Length));
    }
}
