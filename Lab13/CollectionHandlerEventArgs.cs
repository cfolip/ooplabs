using System;

namespace Lab13
{
    public delegate void CollectionHandler(object source, CollectionHandlerEventArgs args);

    public class CollectionHandlerEventArgs : EventArgs
    {
        public string CollectionName { get; set; }
        public string Change { get; set; }
        public object Item { get; set; }

        public CollectionHandlerEventArgs() : this("", "", null) { }

        public CollectionHandlerEventArgs(string collectionName, string change, object item)
        {
            CollectionName = collectionName;
            Change = change;
            Item = item;
        }

        public override string ToString()
        {
            return CollectionName + ": " + Change + "; " + Item;
        }
    }
}
