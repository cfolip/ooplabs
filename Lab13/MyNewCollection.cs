using System;
using Lab12;

namespace Lab13
{
    public class MyNewCollection<T> : MyCollection<T> where T : class, ICloneable
    {
        private readonly Func<T> createItem;
        public string Name { get; set; }

        public event CollectionHandler CollectionCountChanged;
        public event CollectionHandler CollectionReferenceChanged;

        public MyNewCollection() : this("Без названия") { }

        public MyNewCollection(string name) : this(name, null) { }

        public MyNewCollection(string name, Func<T> factory)
        {
            Name = name;
            createItem = factory;
        }

        protected virtual void OnCollectionCountChanged(string change, T item)
        {
            if (CollectionCountChanged != null)
                CollectionCountChanged(this, new CollectionHandlerEventArgs(Name, change, item));
        }

        protected virtual void OnCollectionReferenceChanged(T item)
        {
            if (CollectionReferenceChanged != null)
                CollectionReferenceChanged(this, new CollectionHandlerEventArgs(Name, "замена", item));
        }

        public void AddDefaults()
        {
            AddDefaults(1);
        }

        public void AddDefaults(int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (createItem == null)
                throw new InvalidOperationException("Для автоматического заполнения передайте функцию создания элемента.");
            for (int i = 0; i < count; i++)
                Add(createItem());
        }

        public override void Add(T item)
        {
            base.Add(item);
            OnCollectionCountChanged("добавление", item);
        }

        public override void Add(params T[] elements)
        {
            foreach (T element in elements)
                Add(element);
        }

        public void Add(object[] elements)
        {
            foreach (object element in elements)
                if (!(element is T))
                    throw new ArgumentException("Не все объекты соответствуют типу коллекции.", nameof(elements));
            foreach (object element in elements)
                Add((T)element);
        }

        public override bool InsertAfter(Predicate<T> match, T item)
        {
            if (!base.InsertAfter(match, item))
                return false;
            OnCollectionCountChanged("добавление", item);
            return true;
        }

        public bool Remove(int index)
        {
            return RemoveAt(index);
        }

        public override bool RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                return false;
            T item = base[index];
            base.RemoveAt(index);
            OnCollectionCountChanged("удаление", item);
            return true;
        }

        public override T this[int index]
        {
            get { return base[index]; }
            set
            {
                if (object.ReferenceEquals(base[index], value))
                    return;
                base[index] = value;
                OnCollectionReferenceChanged(value);
            }
        }

        public override void Clear()
        {
            while (Count > 0)
                RemoveAt(Count - 1);
            base.Clear();
        }
    }
}
