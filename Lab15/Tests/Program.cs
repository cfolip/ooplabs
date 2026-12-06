using System;
using System.IO;
using System.Threading;
using Lab15;

class Tests
{
    static void Main()
    {
        string path = Path.GetTempFileName();
        try
        {
            Check(-5, 20, 3, path, new int[] { 2, 3, 5, 7, 11, 13, 17, 19 });
            Check(2, 2, 1, path, new int[] { 2 });
            Check(14, 16, 3, path, new int[0]);
            Check(int.MaxValue, int.MaxValue, 1, path, new int[] { int.MaxValue });
            Check(11, 17, 3, path, new int[] { 11, 13, 17 });
            bool invalid = false;
            try
            {
                PrimeSearch.WritePrimes(9, 8, new[] { ThreadPriority.Normal }, path);
            }
            catch (ArgumentException)
            {
                invalid = true;
            }
            if (!invalid)
                throw new Exception("Обратный интервал должен быть отклонён.");
            Console.WriteLine("Лабораторная №15: 6 проверок прошли.");
        }
        finally
        {
            File.Delete(path);
        }
    }

    static void Check(int start, int end, int workers, string path, int[] expected)
    {
        ThreadPriority[] priorities = new ThreadPriority[workers];
        for (int i = 0; i < workers; i++)
            priorities[i] = (ThreadPriority)(i % 5);
        int[] found = PrimeSearch.WritePrimes(start, end, priorities, path);
        string[] lines = File.ReadAllLines(path);
        int[] actual = new int[lines.Length];
        for (int i = 0; i < lines.Length; i++)
            actual[i] = int.Parse(lines[i]);
        Array.Sort(actual);

        int total = 0;
        foreach (int n in found)
            total += n;
        if (actual.Length != expected.Length || total != actual.Length)
            throw new Exception("Неверное число результатов.");
        for (int i = 0; i < actual.Length; i++)
            if (actual[i] != expected[i])
                throw new Exception("Неверное число в файле.");
    }
}
