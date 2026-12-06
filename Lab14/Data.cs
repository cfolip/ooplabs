using System.Collections.Generic;
using OopModels;

namespace Lab14
{
    static class Data
    {
        public const int PopulationLimit = 8000000;

        // Округлённые учебные данные; источник не нужен для проверки запросов.
        public static Queue<Dictionary<string, State>> CreateEarth()
        {
            var earth = new Queue<Dictionary<string, State>>();
            earth.Enqueue(new Dictionary<string, State>
            {
                { "Норвегия", new Kingdom("Норвегия", "Европа", 5500000, "Харальд V", "Глюксбурги") { Area = 385207 } },
                { "Швеция", new Kingdom("Швеция", "Европа", 10600000, "Карл XVI Густав", "Бернадоты") { Area = 450295 } },
                { "Австрия", new Republic("Австрия", "Европа", 9100000, "Александер Ван дер Беллен") { Area = 83879 } }
            });
            earth.Enqueue(new Dictionary<string, State>
            {
                { "Япония", new Monarchy("Япония", "Азия", 124000000, "Нарухито") { Area = 377975 } },
                { "Индия", new Republic("Индия", "Азия", 1430000000, "Драупади Мурму") { Area = 3287263 } },
                { "Таиланд", new Kingdom("Таиланд", "Азия", 72000000, "Рама X", "Чакри") { Area = 513120 } }
            });
            earth.Enqueue(new Dictionary<string, State>
            {
                { "Египет", new Republic("Египет", "Африка", 113000000, "Абдул-Фаттах ас-Сиси") { Area = 1002450 } },
                { "Марокко", new Kingdom("Марокко", "Африка", 37700000, "Мухаммед VI", "Алауиты") { Area = 446550 } }
            });
            return earth;
        }

        public static Dictionary<string, string> CreateCapitalIndex()
        {
            return new Dictionary<string, string>
            {
                { "Норвегия", "Осло" },
                { "Швеция", "Стокгольм" },
                { "Австрия", "Вена" },
                { "Япония", "Токио" },
                { "Индия", "Нью-Дели" },
                { "Таиланд", "Бангкок" },
                { "Египет", "Каир" },
                { "Мексика", "Мехико" }
            };
        }
    }
}
