using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab15
{
    sealed class MainForm : Form
    {
        readonly NumericUpDown first = new NumericUpDown();
        readonly NumericUpDown last = new NumericUpDown();
        readonly NumericUpDown workers = new NumericUpDown();
        readonly DataGridView priorities = new DataGridView();
        readonly Button start = new Button();
        readonly TextBox result = new TextBox();

        public MainForm()
        {
            Text = "Лабораторная №15. Вариант 3: поиск простых чисел";
            ClientSize = new Size(670, 455);
            MinimumSize = new Size(675, 488);

            AddRangeInput(first, "От", 14, 1);
            AddRangeInput(last, "До", 160, 100);
            Label countLabel = new Label { Left = 315, Top = 17, Width = 60, Text = "Потоки:" };
            Controls.Add(countLabel);
            workers.SetBounds(380, 13, 70, 26);
            workers.Minimum = 1;
            workers.Maximum = 32;
            workers.Value = 3;
            Controls.Add(workers);

            priorities.SetBounds(14, 48, 439, 157);
            priorities.AllowUserToAddRows = false;
            priorities.AllowUserToDeleteRows = false;
            priorities.RowHeadersVisible = false;
            priorities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            priorities.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Поток", ReadOnly = true });
            priorities.Columns.Add(new DataGridViewComboBoxColumn
            {
                HeaderText = "Приоритет потока",
                DataSource = Enum.GetValues(typeof(ThreadPriority)),
                ValueType = typeof(ThreadPriority)
            });
            Controls.Add(priorities);
            workers.ValueChanged += (sender, e) => FillPriorities();
            FillPriorities();

            start.Text = "Найти и сохранить";
            start.SetBounds(465, 48, 185, 34);
            start.Click += FindClick;
            Controls.Add(start);

            result.SetBounds(14, 215, 636, 225);
            result.Multiline = true;
            result.ScrollBars = ScrollBars.Vertical;
            result.ReadOnly = true;
            result.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            result.Text = "Укажи интервал, количество потоков и приоритет каждого потока.";
            Controls.Add(result);
            FormClosing += (sender, e) => { if (!start.Enabled) e.Cancel = true; };
        }

        void AddRangeInput(NumericUpDown input, string caption, int left, int initialValue)
        {
            Controls.Add(new Label { Left = left, Top = 17, Width = 30, Text = caption });
            input.SetBounds(left + 33, 13, 104, 26);
            input.Minimum = int.MinValue;
            input.Maximum = int.MaxValue;
            input.Value = initialValue;
            Controls.Add(input);
        }

        void FillPriorities()
        {
            priorities.Rows.Clear();
            for (int i = 0; i < (int)workers.Value; i++)
                priorities.Rows.Add(i + 1, ThreadPriority.Normal);
        }

        async void FindClick(object sender, EventArgs e)
        {
            int from = (int)first.Value;
            int to = (int)last.Value;
            long count = (long)to - from + 1;
            if (count < priorities.Rows.Count || count > 1000000)
            {
                result.Text = "Проверь границы: в интервале должно быть не меньше чисел, чем потоков, и не больше 1 000 000.";
                return;
            }

            priorities.EndEdit();
            ThreadPriority[] selected = new ThreadPriority[priorities.Rows.Count];
            for (int i = 0; i < selected.Length; i++)
                selected[i] = (ThreadPriority)priorities.Rows[i].Cells[1].Value;

            using (SaveFileDialog file = new SaveFileDialog())
            {
                file.Filter = "Текстовый файл (*.txt)|*.txt";
                file.FileName = "primes.txt";
                if (file.ShowDialog(this) != DialogResult.OK)
                    return;

                start.Enabled = false;
                workers.Enabled = false;
                priorities.Enabled = false;
                result.Text = "Идёт поиск...";
                try
                {
                    string path = file.FileName;
                    int[] found = await Task.Run(() => PrimeSearch.WritePrimes(from, to, selected, path));
                    int total = 0;
                    for (int i = 0; i < found.Length; i++)
                        total += found[i];
                    result.Text = "Найдено простых чисел: " + total + Environment.NewLine +
                        "Файл: " + path + Environment.NewLine;
                    for (int i = 0; i < found.Length; i++)
                        result.AppendText("Поток " + (i + 1) + ": " + found[i] + Environment.NewLine);
                }
                catch (Exception exception)
                {
                    result.Text = "Ошибка: " + exception.Message;
                }
                finally
                {
                    priorities.Enabled = true;
                    workers.Enabled = true;
                    start.Enabled = true;
                }
            }
        }
    }
}
