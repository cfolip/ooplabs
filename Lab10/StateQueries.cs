using System;
using System.Collections;
using OopModels;

static class StateQueries
{
    public static int CountRepublics(State[] countries)
    {
        int count = 0;
        foreach (State country in countries)
            if (country is Republic)
                count++;
        return count;
    }

    public static string MonarchsIn(State[] countries, string continent)
    {
        string names = "";
        foreach (State country in countries)
        {
            Monarchy monarchy = country as Monarchy;
            if (monarchy != null && string.Equals(monarchy.Continent, continent, StringComparison.OrdinalIgnoreCase))
            {
                if (names.Length != 0)
                    names += ", ";
                names += monarchy.Monarch;
            }
        }
        return names;
    }

    public static long KingdomPopulation(State[] countries)
    {
        long sum = 0;
        foreach (State country in countries)
            if (country.GetType() == typeof(Kingdom))
                sum += country.Population;
        return sum;
    }
}

class ByPopulation : IComparer
{
    public int Compare(object x, object y)
    {
        State first = (State)x;
        State second = (State)y;
        int result = first.Population.CompareTo(second.Population);
        if (result == 0)
            result = first.CompareTo(second);
        return result;
    }
}
