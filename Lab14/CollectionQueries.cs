using System;
using System.Collections.Generic;
using System.Linq;
using Lab13;

namespace Lab14
{
    static class CollectionQueries
    {
        public static IEnumerable<T> SelectItems<T>(this MyNewCollection<T> collection, Func<T, bool> condition)
            where T : class, ICloneable
        {
            return collection.Where(condition);
        }

        public static double CalculateTotal<T>(this MyNewCollection<T> collection, Func<T, double> getValue)
            where T : class, ICloneable
        {
            return collection.Sum(getValue);
        }

        public static IEnumerable<T> SortItems<T>(this MyNewCollection<T> collection,
            Func<T, int> getValue, bool descending) where T : class, ICloneable
        {
            if (descending)
                return collection.OrderByDescending(getValue);
            return collection.OrderBy(getValue);
        }

        public static IEnumerable<IGrouping<string, T>> GroupItems<T>(this MyNewCollection<T> collection,
            Func<T, string> getKey) where T : class, ICloneable
        {
            return collection.GroupBy(getKey);
        }
    }
}
