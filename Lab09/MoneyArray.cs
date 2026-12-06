using System;

public class MoneyArray
{
    private readonly Money[] items;
    private static int createdCount;

    public static int CreatedCount { get { return createdCount; } }
    public int Length { get { return items.Length; } }

    public MoneyArray()
    {
        items = new Money[0];
        createdCount++;
    }

    public MoneyArray(int size, Random random)
    {
        if (size < 0)
            throw new ArgumentException("Размер массива должен быть неотрицательным.");
        items = new Money[size];
        for (int i = 0; i < size; i++)
            items[i] = new Money(random.Next(0, 101), random.Next(0, 100));
        createdCount++;
    }

    public MoneyArray(Money[] values)
    {
        items = new Money[values.Length];
        for (int i = 0; i < values.Length; i++)
            items[i] = values[i];
        createdCount++;
    }

    public Money this[int index]
    {
        get
        {
            CheckIndex(index);
            return items[index];
        }
        set
        {
            CheckIndex(index);
            items[index] = value;
        }
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= Length)
            throw new ArgumentException("Индекс за пределами массива.");
    }

    public void Print()
    {
        ConsoleMenu.PrintArray(this);
    }
}
