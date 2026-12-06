using System;
using System.Globalization;
using System.IO;
using System.Threading;

namespace Lab15
{
    public static class PrimeSearch
    {
        public static bool IsPrime(int number)
        {
            if (number < 2)
                return false;
            for (int divisor = 2; divisor <= number / divisor; divisor++)
                if (number % divisor == 0)
                    return false;
            return true;
        }

        public static int[] WritePrimes(int first, int last, ThreadPriority[] priorities, string path)
        {
            long count = (long)last - first + 1;
            if (count < 1 || count > 1000000)
                throw new ArgumentException("Интервал должен содержать от 1 до 1 000 000 чисел.");
            if (priorities.Length < 1 || priorities.Length > count || priorities.Length > 32)
                throw new ArgumentException("Задайте от 1 до 32 потоков, не больше числа элементов.");

            object fileLock = new object();
            Exception writeError = null;
            int[] found = new int[priorities.Length];
            Thread[] threads = new Thread[priorities.Length];

            using (StreamWriter writer = new StreamWriter(path))
            {
                for (int i = 0; i < threads.Length; i++)
                {
                    int index = i;
                    long left = first + count * i / threads.Length;
                    long right = first + count * (i + 1) / threads.Length - 1;
                    threads[i] = new Thread(() =>
                    {
                        for (long value = left; value <= right; value++)
                        {
                            if (!IsPrime((int)value))
                                continue;

                            // Все потоки пишут в один файл. Записи не перемешиваются.
                            lock (fileLock)
                            {
                                if (writeError != null)
                                    return;
                                try
                                {
                                    writer.WriteLine(value.ToString(CultureInfo.InvariantCulture));
                                    found[index]++;
                                }
                                catch (IOException exception)
                                {
                                    writeError = exception;
                                    return;
                                }
                            }
                        }
                    });
                    threads[i].Priority = priorities[i];
                }

                int started = 0;
                try
                {
                    for (; started < threads.Length; started++)
                        threads[started].Start();
                }
                finally
                {
                    for (int i = 0; i < started; i++)
                        threads[i].Join();
                }
                if (writeError != null)
                    throw new IOException("Не удалось записать результат.", writeError);
            }
            return found;
        }
    }
}
