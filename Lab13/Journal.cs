using System.Collections.Generic;

namespace Lab13
{
    public class JournalEntry
    {
        public string CollectionName { get; set; }
        public string Change { get; set; }
        public string ObjectData { get; set; }

        public JournalEntry(string collectionName, string change, string objectData)
        {
            CollectionName = collectionName;
            Change = change;
            ObjectData = objectData;
        }

        public override string ToString()
        {
            return CollectionName + ": " + Change + "; " + ObjectData;
        }
    }

    public class Journal
    {
        private readonly List<JournalEntry> entries = new List<JournalEntry>();
        public JournalEntry[] Entries { get { return entries.ToArray(); } }

        public void Record(object source, CollectionHandlerEventArgs args)
        {
            string data = args.Item == null ? "" : args.Item.ToString();
            entries.Add(new JournalEntry(args.CollectionName, args.Change, data));
        }

        public override string ToString()
        {
            return string.Join("\n", entries);
        }
    }
}
