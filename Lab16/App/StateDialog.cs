using System.Globalization;

namespace Lab16;

internal class StateDialog : Form
{
    private readonly ComboBox kind = new ComboBox();
    private readonly TextBox name = new TextBox();
    private readonly TextBox continent = new TextBox();
    private readonly TextBox population = new TextBox();
    private readonly TextBox area = new TextBox();
    private readonly TextBox leader = new TextBox();
    private readonly TextBox dynasty = new TextBox();
    private readonly TextBox note = new TextBox();
    public StateRow Row { get; private set; }

    public StateDialog(StateRow row)
    {
        Text = "Данные государства";
        ClientSize = new Size(420, 327);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        kind.DropDownStyle = ComboBoxStyle.DropDownList;
        for (int i = 1; i <= 4; i++)
            kind.Items.Add(StateRow.KindName(i));
        kind.SelectedIndex = row.Kind - 1;
        name.Text = row.Name;
        continent.Text = row.Continent;
        population.Text = row.Population.ToString();
        area.Text = row.Area.ToString(CultureInfo.CurrentCulture);
        leader.Text = row.Leader;
        dynasty.Text = row.Dynasty;
        note.Text = row.Note;

        Place("Тип", kind, 15);
        Place("Название (ключ)", name, 48);
        Place("Континент", continent, 81);
        Place("Население", population, 114);
        Place("Площадь, км²", area, 147);
        Place("Президент / монарх", leader, 180);
        Place("Династия", dynasty, 213);
        Place("Примечание", note, 246);
        kind.SelectedIndexChanged += delegate { SetEnabledFields(); };
        SetEnabledFields();

        Button ok = new Button { Text = "Сохранить", Left = 223, Top = 287 };
        Button cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 320, Top = 287 };
        ok.Click += delegate { Save(); };
        Controls.AddRange(new Control[] { ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
    }

    private void Place(string caption, Control control, int y)
    {
        Controls.Add(new Label { Text = caption, Left = 10, Top = y + 3, Width = 152 });
        control.Left = 166;
        control.Top = y;
        control.Width = 235;
        Controls.Add(control);
    }

    private void SetEnabledFields()
    {
        leader.Enabled = kind.SelectedIndex >= 1;
        dynasty.Enabled = kind.SelectedIndex == 3;
    }

    private void Save()
    {
        int number;
        double km;
        if (!int.TryParse(population.Text, out number) || !double.TryParse(area.Text, out km))
        {
            MessageBox.Show(this, "Население и площадь должны быть числами.");
            return;
        }
        StateRow row = new StateRow
        {
            Kind = kind.SelectedIndex + 1, Name = name.Text, Continent = continent.Text,
            Population = number, Area = km, Leader = leader.Enabled ? leader.Text : "",
            Dynasty = dynasty.Enabled ? dynasty.Text : "", Note = note.Text
        };
        try { row.ToState(); }
        catch (InvalidDataException error)
        {
            MessageBox.Show(this, error.Message);
            return;
        }
        catch (ArgumentException error)
        {
            MessageBox.Show(this, error.Message);
            return;
        }
        Row = row;
        DialogResult = DialogResult.OK;
    }
}
