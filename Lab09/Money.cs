using System;

public class Money
{
    private int rubles;
    private int kopeks;
    private static int createdCount;

    public static int CreatedCount { get { return createdCount; } }

    public int Rubles
    {
        get { return rubles; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Рубли не могут быть отрицательными.");
            rubles = value;
        }
    }

    public int Kopeks
    {
        get { return kopeks; }
        set
        {
            if (value < 0 || value > 99)
                throw new ArgumentException("Количество копеек должно быть от 0 до 99.");
            kopeks = value;
        }
    }

    public Money() : this(0, 0) { }

    public Money(int rubles, int kopeks)
    {
        Rubles = rubles;
        Kopeks = kopeks;
        createdCount++;
    }

    internal long TotalKopeks()
    {
        return (long)Rubles * 100 + Kopeks;
    }

    internal static Money FromKopeks(long value)
    {
        if (value < 0)
            value = 0;
        if (value / 100 > int.MaxValue)
            throw new ArgumentException("Слишком большая денежная сумма.");
        return new Money((int)(value / 100), (int)(value % 100));
    }

    public Money SubtractKopeks(int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Число вычитаемых копеек должно быть неотрицательным.");
        return FromKopeks(TotalKopeks() - amount);
    }

    public static Money SubtractKopeks(Money money, int amount)
    {
        return money.SubtractKopeks(amount);
    }

    public static Money operator --(Money money)
    {
        return money.SubtractKopeks(1);
    }

    public static Money operator ++(Money money)
    {
        return FromKopeks(money.TotalKopeks() + 1);
    }

    public static explicit operator int(Money money)
    {
        return money.Rubles;
    }

    public static implicit operator bool(Money money)
    {
        return money.TotalKopeks() != 0;
    }

    public static Money operator -(Money money, int amount)
    {
        // В варианте 13 для операции с целым числом указано увеличение копеек.
        if (amount < 0)
            throw new ArgumentException("Число прибавляемых копеек должно быть неотрицательным.");
        return FromKopeks(money.TotalKopeks() + amount);
    }

    public static Money operator -(int amount, Money money)
    {
        return money - amount;
    }

    public static Money operator -(Money left, Money right)
    {
        return FromKopeks(left.TotalKopeks() - right.TotalKopeks());
    }

    public override string ToString()
    {
        return Rubles + " руб. " + Kopeks.ToString("D2") + " коп.";
    }
}
