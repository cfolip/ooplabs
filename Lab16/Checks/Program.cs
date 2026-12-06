using System.Globalization;
using System.Text.Json;
using Lab16;

internal static class Program
{
    private static void Check(bool condition, string title)
    {
        if (!condition)
            throw new Exception("Не прошла проверка: " + title);
        Console.WriteLine("OK: " + title);
    }

    private static bool Invalid(Action action)
    {
        try { action(); }
        catch (InvalidDataException) { return true; }
        catch (IOException) { return true; }
        catch (InvalidOperationException) { return true; }
        catch (ArgumentException) { return true; }
        catch (JsonException) { return true; }
        catch (FormatException) { return true; }
        return false;
    }

    private static StateRow NewRow(int kind, string name, int population, double area)
    {
        return new StateRow
        {
            Kind = kind, Name = name, Continent = "Европа", Population = population, Area = area,
            Leader = kind >= 2 ? "Александр" : "", Dynasty = kind == 4 ? "Династия А" : "", Note = "Примечание"
        };
    }

    private static int Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = Path.Combine(Path.GetTempPath(), "oop16-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            Registry test = new Registry(Path.Combine(folder, "journal.txt"));
            Check(test.View().Count == 0, "показ пустой коллекции");
            Check(test.RunQueries(10).Contains("нет данных"), "запросы в пустой коллекции");
            test.Generate(12);
            Check(test.View().Count == 12 && test.View().Select(row => row.Kind).Distinct().Count() == 4
                && test.View().Select(row => row.Name).Distinct().Count() == 12, "заполнение 12 объектов четырёх типов");
            Check(Invalid(() => test.Generate(-1)) && test.View().Count == 12, "неверное количество");
            test.Generate(0);

            test.Add(NewRow(4, "Гамма", 300, 20.5));
            test.Add(NewRow(2, "Бета", 200, 10));
            test.Add(NewRow(3, "Альфа", 100, 5.5));
            test.Add(NewRow(1, "Дельта", 400, 4));
            Check(test.View().Count == 4 && Invalid(() => test.Add(NewRow(1, " бета ", 2, 2))), "добавление и отказ от повтора ключа");
            Check(test.Find(" бета ").Kind == 2 && test.Find("неизвестно") == null, "поиск по ключу");
            Check(test.Update("Бета", NewRow(2, "Эпсилон", 250, 10))
                && test.Find("Эпсилон").Population == 250 && test.Find("Бета") == null,
                "изменение записи и ключа");
            Check(!test.Update("неизвестно", NewRow(1, "Другая", 1, 1))
                && Invalid(() => test.Update("Эпсилон", NewRow(2, "Альфа", 2, 2))), "отказ от изменения");
            Check(test.Sort(2).Select(row => row.Population).SequenceEqual(new[] { 100, 250, 300, 400 }), "сортировка населения");
            Check(test.Sort(1).Select(row => row.Name).SequenceEqual(new[] { "Альфа", "Гамма", "Дельта", "Эпсилон" }), "сортировка названия");
            Check(test.Sort(3).Select(row => row.Area).SequenceEqual(new[] { 4.0, 5.5, 10.0, 20.5 }), "сортировка площади");
            Check(test.Filter(4, "европа", 300).Single().Name == "Гамма"
                && test.Filter(4, "Азия", 0).Count == 0 && test.Filter(0, "", 250).Count == 3, "фильтры типа и поля");
            string report = test.RunQueries(250);
            Check(report.Contains("не менее 250: 3") && report.Contains("население: 100")
                && report.Contains("площадь: 10.00"), "подсчёт, минимум и среднее");
            string reportPath = Path.Combine(folder, "report.txt");
            test.SaveReport(reportPath);
            Check(Registry.ReadText(reportPath) == report, "запись и чтение отчёта");

            foreach (FileFormat format in Enum.GetValues<FileFormat>())
            {
                string path = Path.Combine(folder, "states." + format.ToString().ToLowerInvariant());
                string snapshot = JsonSerializer.Serialize(test.Snapshot());
                test.Save(path, format);
                Registry loaded = new Registry(Path.Combine(folder, "loaded-journal.txt"));
                loaded.Load(path, format);
                Check(JsonSerializer.Serialize(loaded.Snapshot()) == snapshot && loaded.Find("Гамма").Dynasty == "Династия А",
                    "сохранение и восстановление всех полей: " + format);

                File.WriteAllText(path, "неизвестный файл");
                Check(Invalid(() => loaded.Load(path, format)) && JsonSerializer.Serialize(loaded.Snapshot()) == snapshot,
                    "неверный файл без потери коллекции: " + format);
            }
            Check(!test.Remove("неизвестно") && test.Remove("Гамма") && test.Find("Гамма") == null, "удаление по ключу");
            string journal = Registry.ReadText(test.JournalPath);
            Check(journal.Contains("добавление") && journal.Contains("замена") && journal.Contains("удаление")
                && journal.Contains("сортировка") && journal.Contains("выполнены три запроса"), "текстовый журнал");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }
}
