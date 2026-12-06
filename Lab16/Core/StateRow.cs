using OopModels;

namespace Lab16;

// Общая запись для трёх форматов. Kind позволяет восстановить подкласс.
public class StateRow
{
    public int Kind { get; set; }
    public string Name { get; set; } = "";
    public string Continent { get; set; } = "";
    public int Population { get; set; }
    public double Area { get; set; } = 1;
    public string Leader { get; set; } = "";
    public string Dynasty { get; set; } = "";
    public string Note { get; set; } = "";

    public static string KindName(int kind)
    {
        switch (kind)
        {
            case 1: return "Государство";
            case 2: return "Республика";
            case 3: return "Монархия";
            case 4: return "Королевство";
            default: return "Все типы";
        }
    }

    public static StateRow FromState(State state)
    {
        StateRow row = new StateRow();
        row.Name = state.Name;
        row.Continent = state.Continent;
        row.Population = state.Population;
        row.Area = state.Area;
        row.Note = state.Note.Text;
        if (state is Kingdom kingdom)
        {
            row.Kind = 4;
            row.Leader = kingdom.Monarch;
            row.Dynasty = kingdom.Dynasty;
        }
        else if (state is Monarchy monarchy)
        {
            row.Kind = 3;
            row.Leader = monarchy.Monarch;
        }
        else if (state is Republic republic)
        {
            row.Kind = 2;
            row.Leader = republic.President;
        }
        else
            row.Kind = 1;
        return row;
    }

    public State ToState()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Continent)
            || Population < 0 || !double.IsFinite(Area) || Area <= 0)
            throw new InvalidDataException("Неверные поля государства.");
        if (Kind >= 2 && string.IsNullOrWhiteSpace(Leader))
            throw new InvalidDataException("Введите имя главы государства.");
        if (Kind == 4 && string.IsNullOrWhiteSpace(Dynasty))
            throw new InvalidDataException("Введите династию королевства.");

        State state;
        switch (Kind)
        {
            case 1: state = new State(Name.Trim(), Continent.Trim(), Population); break;
            case 2: state = new Republic(Name.Trim(), Continent.Trim(), Population, Leader.Trim()); break;
            case 3: state = new Monarchy(Name.Trim(), Continent.Trim(), Population, Leader.Trim()); break;
            case 4: state = new Kingdom(Name.Trim(), Continent.Trim(), Population, Leader.Trim(), Dynasty.Trim()); break;
            default: throw new InvalidDataException("Неизвестный тип объекта.");
        }
        state.Area = Area;
        state.Note.Text = Note ?? "";
        return state;
    }
}

public class StateDocument
{
    public int Version { get; set; }
    public List<StateRow> Rows { get; set; } = new List<StateRow>();
}
