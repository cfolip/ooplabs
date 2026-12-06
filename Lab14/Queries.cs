using System;
using System.Collections.Generic;
using System.Linq;
using OopModels;

namespace Lab14
{
    static class Queries
    {
        public static string[] SelectQuery(IEnumerable<State> source)
        {
            var result = from state in source
                         where state.Population >= Data.PopulationLimit
                         select state.Name;
            return result.ToArray();
        }

        public static string[] SelectMethods(IEnumerable<State> source)
        {
            return source.Where(state => state.Population >= Data.PopulationLimit)
                         .Select(state => state.Name).ToArray();
        }

        public static string[] SelectLoop(State[] source)
        {
            var result = new List<string>();
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i].Population >= Data.PopulationLimit)
                    result.Add(source[i].Name);
            }
            return result.ToArray();
        }

        static IEnumerable<string> EuropeQuery(IEnumerable<State> source)
        {
            return from state in source where state.Continent == "Европа" select state.Name;
        }

        static IEnumerable<string> PopulousQuery(IEnumerable<State> source)
        {
            return from state in source where state.Population >= Data.PopulationLimit select state.Name;
        }

        static IEnumerable<string> EuropeMethods(IEnumerable<State> source)
        {
            return source.Where(state => state.Continent == "Европа").Select(state => state.Name);
        }

        static IEnumerable<string> PopulousMethods(IEnumerable<State> source)
        {
            return source.Where(state => state.Population >= Data.PopulationLimit).Select(state => state.Name);
        }

        public static string[] UnionQuery(IEnumerable<State> source)
        {
            return EuropeQuery(source).Union(PopulousQuery(source)).ToArray();
        }

        public static string[] UnionMethods(IEnumerable<State> source)
        {
            return EuropeMethods(source).Union(PopulousMethods(source)).ToArray();
        }

        public static string[] ExceptQuery(IEnumerable<State> source)
        {
            return EuropeQuery(source).Except(PopulousQuery(source)).ToArray();
        }

        public static string[] ExceptMethods(IEnumerable<State> source)
        {
            return EuropeMethods(source).Except(PopulousMethods(source)).ToArray();
        }

        public static string[] IntersectQuery(IEnumerable<State> source)
        {
            return EuropeQuery(source).Intersect(PopulousQuery(source)).ToArray();
        }

        public static string[] IntersectMethods(IEnumerable<State> source)
        {
            return EuropeMethods(source).Intersect(PopulousMethods(source)).ToArray();
        }

        public static long SumQuery(IEnumerable<State> source)
        {
            return (from state in source select (long)state.Population).Sum();
        }

        public static long SumMethods(IEnumerable<State> source)
        {
            return source.Select(state => (long)state.Population).Sum();
        }

        public static long MaxQuery(IEnumerable<State> source)
        {
            return (from state in source select (long)state.Population).Max();
        }

        public static long MaxMethods(IEnumerable<State> source)
        {
            return source.Select(state => (long)state.Population).Max();
        }

        public static long MinQuery(IEnumerable<State> source)
        {
            return (from state in source select (long)state.Population).Min();
        }

        public static long MinMethods(IEnumerable<State> source)
        {
            return source.Select(state => (long)state.Population).Min();
        }

        public static double AverageQuery(IEnumerable<State> source)
        {
            return (from state in source select (long)state.Population).Average();
        }

        public static double AverageMethods(IEnumerable<State> source)
        {
            return source.Select(state => (long)state.Population).Average();
        }

        public static string[] GroupQuery(IEnumerable<State> source)
        {
            var result = from state in source
                         group state by state.Continent into countries
                         orderby countries.Key
                         select countries.Key + ": " + countries.Count();
            return result.ToArray();
        }

        public static string[] GroupMethods(IEnumerable<State> source)
        {
            return source.GroupBy(state => state.Continent).OrderBy(group => group.Key)
                         .Select(group => group.Key + ": " + group.Count()).ToArray();
        }

        public static string[] DensityQuery(IEnumerable<State> source)
        {
            var result = from state in source
                         where state.Area > 0
                         let density = state.Population / state.Area
                         select new { state.Name, Density = density };
            return result.Select(row => $"{row.Name}: {row.Density:F2} чел./км²").ToArray();
        }

        public static string[] DensityMethods(IEnumerable<State> source)
        {
            return source.Where(state => state.Area > 0)
                         .Select(state => new { state.Name, Density = state.Population / state.Area })
                         .Select(row => $"{row.Name}: {row.Density:F2} чел./км²").ToArray();
        }

        public static string[] JoinQuery(IEnumerable<State> source, Dictionary<string, string> capitals)
        {
            var result = from state in source
                         join capital in capitals on state.Name equals capital.Key
                         select state.Name + " — " + capital.Value;
            return result.ToArray();
        }

        public static string[] JoinMethods(IEnumerable<State> source, Dictionary<string, string> capitals)
        {
            return source.Join(capitals, state => state.Name, capital => capital.Key,
                               (state, capital) => state.Name + " — " + capital.Value).ToArray();
        }
    }
}
