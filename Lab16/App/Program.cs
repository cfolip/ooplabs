namespace Lab16;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OopLab16");
        Directory.CreateDirectory(folder);
        Application.Run(new MainForm(new Registry(Path.Combine(folder, "journal.txt"))));
    }
}
