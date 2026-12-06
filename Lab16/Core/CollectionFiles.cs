using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lab16;

public enum FileFormat { Binary, Json, Xml }

public static class CollectionFiles
{
    private static readonly byte[] Signature = Encoding.ASCII.GetBytes("OOP16");
    private const int CurrentVersion = 1;
    private const int MaxRows = 10000;

    public static void Save(string path, FileFormat format, List<StateRow> rows)
    {
        StateDocument document = new StateDocument { Version = CurrentVersion, Rows = rows };
        Validate(document);
        using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
        {
            switch (format)
            {
                case FileFormat.Binary:
                    using (BinaryWriter writer = new BinaryWriter(stream))
                    {
                        writer.Write(Signature);
                        writer.Write(document.Version);
                        writer.Write(rows.Count);
                        foreach (StateRow row in rows)
                        {
                            writer.Write(row.Kind);
                            writer.Write(row.Name);
                            writer.Write(row.Continent);
                            writer.Write(row.Population);
                            writer.Write(row.Area);
                            writer.Write(row.Leader ?? "");
                            writer.Write(row.Dynasty ?? "");
                            writer.Write(row.Note ?? "");
                        }
                    }
                    break;
                case FileFormat.Json:
                    JsonSerializer.Serialize(stream, document, new JsonSerializerOptions { WriteIndented = true });
                    break;
                case FileFormat.Xml:
                    XmlSerializer xml = new XmlSerializer(typeof(StateDocument));
                    xml.Serialize(stream, document);
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(format));
            }
        }
    }

    public static List<StateRow> Load(string path, FileFormat format)
    {
        using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
        {
            if (stream.Length > 10 * 1024 * 1024)
                throw new InvalidDataException("Файл коллекции слишком большой.");
            StateDocument document;
            switch (format)
            {
                case FileFormat.Binary:
                    using (BinaryReader reader = new BinaryReader(stream))
                    {
                        if (!reader.ReadBytes(Signature.Length).SequenceEqual(Signature))
                            throw new InvalidDataException("Файл не относится к лабораторной №16.");
                        document = new StateDocument { Version = reader.ReadInt32() };
                        int count = reader.ReadInt32();
                        if (count < 0 || count > MaxRows)
                            throw new InvalidDataException("Некорректное количество записей.");
                        for (int i = 0; i < count; i++)
                        {
                            StateRow row = new StateRow
                            {
                                Kind = reader.ReadInt32(),
                                Name = reader.ReadString(),
                                Continent = reader.ReadString(),
                                Population = reader.ReadInt32(),
                                Area = reader.ReadDouble(),
                                Leader = reader.ReadString(),
                                Dynasty = reader.ReadString(),
                                Note = reader.ReadString()
                            };
                            document.Rows.Add(row);
                        }
                        if (stream.Position != stream.Length)
                            throw new InvalidDataException("Лишние данные в двоичном файле.");
                    }
                    break;
                case FileFormat.Json:
                    document = JsonSerializer.Deserialize<StateDocument>(stream);
                    break;
                case FileFormat.Xml:
                    XmlSerializer xml = new XmlSerializer(typeof(StateDocument));
                    document = (StateDocument)xml.Deserialize(stream);
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(format));
            }

            Validate(document);
            return document.Rows;
        }
    }

    private static void Validate(StateDocument document)
    {
        if (document == null || document.Version != CurrentVersion || document.Rows == null
            || document.Rows.Count > MaxRows)
            throw new InvalidDataException("Неверный формат файла коллекции.");
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (StateRow row in document.Rows)
        {
            if (row == null)
                throw new InvalidDataException("В файле есть пустая запись.");
            if (!names.Add(row.ToState().Name))
                throw new InvalidDataException("Повторяющийся ключ: " + row.Name);
        }
    }
}
