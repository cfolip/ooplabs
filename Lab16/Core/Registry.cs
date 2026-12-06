using System.Text;
using Lab13;
using OopModels;

namespace Lab16;

public class Registry
{
    private readonly MyNewCollection<State> states = new MyNewCollection<State>("Государства");
    private readonly Journal journal = new Journal();
    private readonly Random random = new Random();
    private bool batch;
    public string JournalPath { get; }
    public string LastReport { get; private set; } = "";

    public Registry(string journalPath)
    {
        JournalPath = journalPath;
        states.CollectionCountChanged += OnChange;
        states.CollectionReferenceChanged += OnChange;
    }

    private void OnChange(object source, CollectionHandlerEventArgs args)
    {
        if (!batch)
            Log(args.Change, args.Item);
    }

    private void Log(string action, object details = null)
    {
        journal.Record(this, new CollectionHandlerEventArgs(states.Name, action, details));
        JournalEntry[] entries = journal.Entries;
        using (StreamWriter writer = new StreamWriter(JournalPath, true))
            writer.WriteLine("{0:yyyy-MM-dd HH:mm:ss} | {1}", DateTime.Now, entries[entries.Length - 1]);
    }

    private int FindIndex(string key)
    {
        int index = 0;
        foreach (State state in states)
        {
            if (string.Equals(state.Name, key.Trim(), StringComparison.OrdinalIgnoreCase))
                return index;
            index++;
        }
        return -1;
    }

    public List<StateRow> View()
    {
        Log("просмотр коллекции", states.Count);
        return Snapshot();
    }

    public List<StateRow> Snapshot()
    {
        return states.Select(StateRow.FromState).ToList();
    }

    public StateRow Find(string key)
    {
        int index = FindIndex(key);
        Log(index < 0 ? "поиск: нет результата" : "поиск: найдено", key);
        return index < 0 ? null : StateRow.FromState(states[index]);
    }

    public void Add(StateRow row)
    {
        State value = row.ToState();
        if (FindIndex(value.Name) >= 0)
            throw new ArgumentException("Государство с таким названием уже есть.");
        states.Add(value);
    }

    public bool Update(string key, StateRow row)
    {
        int index = FindIndex(key);
        if (index < 0)
        {
            Log("корректировка: ключ не найден", key);
            return false;
        }
        State value = row.ToState();
        int otherIndex = FindIndex(value.Name);
        if (otherIndex >= 0 && otherIndex != index)
            throw new ArgumentException("Новое название уже занято.");
        states[index] = value;
        return true;
    }

    public bool Remove(string key)
    {
        int index = FindIndex(key);
        if (index < 0)
        {
            Log("удаление: ключ не найден", key);
            return false;
        }
        return states.RemoveAt(index);
    }

    private void ReplaceAll(IEnumerable<State> values)
    {
        batch = true;
        try
        {
            states.Clear();
            foreach (State value in values)
                states.Add(value);
        }
        finally
        {
            batch = false;
        }
    }

    public void Generate(int count)
    {
        if (count < 0 || count > 1000)
            throw new ArgumentException("Введите количество от 0 до 1000.");
        List<State> values = new List<State>();
        int start = random.Next(4);
        for (int i = 0; i < count; i++)
        {
            int kind = (i + start) % 4;
            State value;
            switch (kind)
            {
                case 1: value = new Republic(); break;
                case 2: value = new Monarchy(); break;
                case 3: value = new Kingdom(); break;
                default: value = new State(); break;
            }
            value.RandomInit();
            value.Name = value.Name + " #" + (i + 1);
            values.Add(value);
        }
        ReplaceAll(values);
        Log("случайное заполнение", count);
    }

    public List<StateRow> Sort(int field)
    {
        List<State> sorted;
        switch (field)
        {
            case 1: sorted = states.OrderBy(state => state.Name).ToList(); break;
            case 2: sorted = states.OrderBy(state => state.Population).ToList(); break;
            case 3: sorted = states.OrderBy(state => state.Area).ToList(); break;
            default: throw new ArgumentException("Укажите поле сортировки.");
        }
        ReplaceAll(sorted);
        Log("сортировка", field);
        return Snapshot();
    }

    public List<StateRow> Filter(int kind, string continent, int minimumPopulation)
    {
        if (kind < 0 || kind > 4 || minimumPopulation < 0)
            throw new ArgumentException("Неверное условие фильтрации.");
        List<StateRow> result = Snapshot()
            .Where(row => (kind == 0 || row.Kind == kind)
                && (string.IsNullOrWhiteSpace(continent)
                    || string.Equals(row.Continent, continent.Trim(), StringComparison.OrdinalIgnoreCase))
                && row.Population >= minimumPopulation)
            .ToList();
        Log("фильтр", "найдено: " + result.Count);
        return result;
    }

    public string RunQueries(int minimumPopulation)
    {
        if (minimumPopulation < 0)
            throw new ArgumentException("Население не может быть отрицательным.");

        int count = states.Count(state => state.Population >= minimumPopulation);
        StringBuilder report = new StringBuilder();
        report.AppendLine("Отчёт: Государства");
        report.AppendLine("Количество с населением не менее " + minimumPopulation + ": " + count);
        if (states.Count == 0)
        {
            report.AppendLine("Минимальное население: нет данных");
            report.AppendLine("Средняя площадь: нет данных");
        }
        else
        {
            report.AppendLine("Минимальное население: " + states.Min(state => state.Population));
            report.AppendLine("Средняя площадь: " + states.Average(state => state.Area).ToString("F2"));
        }
        Log("выполнены три запроса", minimumPopulation);
        LastReport = report.ToString();
        return LastReport;
    }

    public void Save(string path, FileFormat format)
    {
        CollectionFiles.Save(path, format, Snapshot());
        Log("сохранение коллекции " + format, Path.GetFileName(path));
    }

    public void Load(string path, FileFormat format)
    {
        List<StateRow> rows = CollectionFiles.Load(path, format);
        List<State> ready = rows.Select(row => row.ToState()).ToList();
        ReplaceAll(ready);
        Log("загрузка коллекции " + format, Path.GetFileName(path));
    }

    public void SaveReport(string path)
    {
        if (string.IsNullOrEmpty(LastReport))
            throw new InvalidOperationException("Сначала выполните запросы.");
        using (StreamWriter writer = new StreamWriter(path))
            writer.Write(LastReport);
        Log("сохранение отчёта", Path.GetFileName(path));
    }

    public static string ReadText(string path)
    {
        using (StreamReader reader = new StreamReader(path))
            return reader.ReadToEnd();
    }
}
