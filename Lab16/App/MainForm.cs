using System.Text.Json;

namespace Lab16;

internal class MainForm : Form
{
    private const string CollectionFilter = "Двоичный файл (*.bin)|*.bin|JSON (*.json)|*.json|XML (*.xml)|*.xml";
    private const string TextFilter = "Текстовый файл (*.txt)|*.txt";
    private readonly Registry registry;
    private readonly DataGridView grid = new DataGridView();
    private readonly Label status = new Label();

    public MainForm(Registry value)
    {
        registry = value;
        Text = "Лабораторная №16. Коллекция государств";
        Width = 1000;
        Height = 570;

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Columns.Add("name", "Название (ключ)");
        grid.Columns.Add("kind", "Тип");
        grid.Columns.Add("continent", "Континент");
        grid.Columns.Add("population", "Население");
        grid.Columns.Add("area", "Площадь, км²");
        grid.Columns.Add("leader", "Глава государства");
        grid.Columns.Add("dynasty", "Династия");
        grid.Columns.Add("note", "Примечание");
        status.Dock = DockStyle.Bottom;
        status.Height = 28;
        status.Text = "Коллекция пуста.";

        MenuStrip menu = new MenuStrip();
        ToolStripMenuItem collection = new ToolStripMenuItem("Коллекция");
        AddMenu(collection, "Сформировать случайно", Generate);
        AddMenu(collection, "Показать все записи", () => ShowRows(registry.View()));
        AddMenu(collection, "Добавить", AddEntry);
        AddMenu(collection, "Удалить по ключу", RemoveEntry);
        AddMenu(collection, "Изменить по ключу", UpdateEntry);
        AddMenu(collection, "Найти по ключу", FindEntry);
        AddMenu(collection, "Сортировать", Sort);
        AddMenu(collection, "Фильтровать", Filter);
        menu.Items.Add(collection);

        ToolStripMenuItem files = new ToolStripMenuItem("Файл");
        AddMenu(files, "Сохранить коллекцию", SaveCollection);
        AddMenu(files, "Загрузить коллекцию", LoadCollection);
        AddMenu(files, "Открыть журнал", OpenJournal);
        AddMenu(files, "Выход", Close);
        menu.Items.Add(files);

        ToolStripMenuItem reports = new ToolStripMenuItem("Запросы и отчёты");
        AddMenu(reports, "Выполнить три запроса", RunQueries);
        AddMenu(reports, "Сохранить отчёт", SaveReport);
        AddMenu(reports, "Открыть отчёт", OpenReport);
        menu.Items.Add(reports);

        MainMenuStrip = menu;
        Controls.Add(grid);
        Controls.Add(status);
        Controls.Add(menu);
    }

    private void AddMenu(ToolStripMenuItem section, string title, Action action)
    {
        ToolStripMenuItem item = new ToolStripMenuItem(title);
        item.Click += delegate { Perform(action); };
        section.DropDownItems.Add(item);
    }

    private void Perform(Action action)
    {
        try { action(); }
        catch (InvalidDataException error) { ShowError(error); }
        catch (IOException error) { ShowError(error); }
        catch (UnauthorizedAccessException error) { ShowError(error); }
        catch (ArgumentException error) { ShowError(error); }
        catch (InvalidOperationException error) { ShowError(error); }
        catch (JsonException error) { ShowError(error); }
        catch (FormatException error) { ShowError(error); }
    }

    private void ShowError(Exception error)
    {
        MessageBox.Show(this, error.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private string SelectedKey()
    {
        if (grid.CurrentRow == null)
            return "";
        return Convert.ToString(grid.CurrentRow.Cells[0].Value);
    }

    private void ShowRows(IEnumerable<StateRow> rows)
    {
        grid.Rows.Clear();
        foreach (StateRow row in rows)
            grid.Rows.Add(row.Name, StateRow.KindName(row.Kind), row.Continent,
                row.Population, row.Area, row.Leader, row.Dynasty, row.Note);
        status.Text = grid.Rows.Count == 0 ? "Нет записей для показа." : "Показано записей: " + grid.Rows.Count;
    }

    private string Ask(string title, string caption, string initial = "")
    {
        using (Form dialog = new Form())
        {
            dialog.Text = title;
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MinimizeBox = false;
            dialog.MaximizeBox = false;
            dialog.ClientSize = new Size(470, 132);
            Label label = new Label { Text = caption, Left = 10, Top = 12, Width = 445, Height = 42 };
            TextBox input = new TextBox { Text = initial, Left = 10, Top = 60, Width = 450 };
            Button ok = new Button { Text = "ОК", DialogResult = DialogResult.OK, Left = 295, Top = 100 };
            Button cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 382, Top = 100 };
            dialog.Controls.AddRange(new Control[] { label, input, ok, cancel });
            dialog.AcceptButton = ok;
            dialog.CancelButton = cancel;
            dialog.ActiveControl = input;
            input.SelectAll();
            return dialog.ShowDialog(this) == DialogResult.OK ? input.Text : null;
        }
    }

    private bool AskNumber(string title, string caption, int min, int max, out int value)
    {
        string text = Ask(title, caption, min.ToString());
        value = 0;
        if (text == null)
            return false;
        if (!int.TryParse(text, out value) || value < min || value > max)
            throw new ArgumentException("Введите целое число от " + min + " до " + max + ".");
        return true;
    }

    private void Generate()
    {
        int count;
        if (AskNumber("Генерация", "Число объектов (0–1000). Текущие записи заменятся.", 0, 1000, out count))
        {
            registry.Generate(count);
            ShowRows(registry.Snapshot());
        }
    }

    private void AddEntry()
    {
        using (StateDialog dialog = new StateDialog(new StateRow { Kind = 1 }))
        {
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            registry.Add(dialog.Row);
            ShowRows(registry.Snapshot());
        }
    }

    private void RemoveEntry()
    {
        string key = Ask("Удаление", "Название государства (ключ):", SelectedKey());
        if (key == null)
            return;
        if (!registry.Remove(key))
            status.Text = "Ключ не найден.";
        else
            ShowRows(registry.Snapshot());
    }

    private void UpdateEntry()
    {
        string key = Ask("Корректировка", "Название государства (ключ):", SelectedKey());
        if (key == null)
            return;
        StateRow old = registry.Find(key);
        if (old == null)
        {
            status.Text = "Ключ не найден.";
            return;
        }
        using (StateDialog dialog = new StateDialog(old))
        {
            if (dialog.ShowDialog(this) == DialogResult.OK && registry.Update(key, dialog.Row))
                ShowRows(registry.Snapshot());
        }
    }

    private void FindEntry()
    {
        string key = Ask("Поиск", "Название государства (ключ):", SelectedKey());
        if (key == null)
            return;
        StateRow value = registry.Find(key);
        if (value == null)
            status.Text = "Ключ не найден.";
        else
            ShowRows(new[] { value });
    }

    private void Sort()
    {
        int field;
        if (AskNumber("Сортировка", "1 — название, 2 — население, 3 — площадь", 1, 3, out field))
            ShowRows(registry.Sort(field));
    }

    private void Filter()
    {
        int kind, minimum;
        if (!AskNumber("Фильтр", "Тип: 0 — все, 1 — государство, 2 — республика, 3 — монархия, 4 — королевство", 0, 4, out kind))
            return;
        string continent = Ask("Фильтр", "Континент (оставь пустым, чтобы показать все):");
        if (continent != null && AskNumber("Фильтр", "Минимальное население:", 0, int.MaxValue, out minimum))
            ShowRows(registry.Filter(kind, continent, minimum));
    }

    private void SaveCollection()
    {
        using (SaveFileDialog dialog = new SaveFileDialog { Filter = CollectionFilter, Title = "Сохранить коллекцию" })
        {
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            registry.Save(dialog.FileName, (FileFormat)(dialog.FilterIndex - 1));
            status.Text = "Коллекция сохранена.";
        }
    }

    private void LoadCollection()
    {
        using (OpenFileDialog dialog = new OpenFileDialog { Filter = CollectionFilter, Title = "Загрузить коллекцию" })
        {
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            registry.Load(dialog.FileName, (FileFormat)(dialog.FilterIndex - 1));
            ShowRows(registry.Snapshot());
        }
    }

    private void RunQueries()
    {
        int minimum;
        if (AskNumber("Запросы", "Минимальное население для подсчёта:", 0, int.MaxValue, out minimum))
            ShowText("Результат запросов", registry.RunQueries(minimum));
    }

    private void SaveReport()
    {
        using (SaveFileDialog dialog = new SaveFileDialog { Filter = TextFilter, Title = "Сохранить отчёт" })
        {
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            registry.SaveReport(dialog.FileName);
            status.Text = "Отчёт сохранён.";
        }
    }

    private void OpenJournal()
    {
        OpenText("Открыть журнал", Path.GetDirectoryName(registry.JournalPath), Path.GetFileName(registry.JournalPath));
    }

    private void OpenReport()
    {
        OpenText("Открыть отчёт", "", "");
    }

    private void OpenText(string title, string directory, string name)
    {
        using (OpenFileDialog dialog = new OpenFileDialog
        {
            Filter = TextFilter, Title = title, InitialDirectory = directory, FileName = name
        })
        {
            if (dialog.ShowDialog(this) == DialogResult.OK)
                ShowText(title, Registry.ReadText(dialog.FileName));
        }
    }

    private void ShowText(string title, string text)
    {
        using (Form dialog = new Form())
        {
            dialog.Text = title;
            dialog.Width = 750;
            dialog.Height = 410;
            dialog.StartPosition = FormStartPosition.CenterParent;
            TextBox field = new TextBox
            {
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill, Text = text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine)
            };
            dialog.Controls.Add(field);
            dialog.ShowDialog(this);
        }
    }
}
