using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab12
{
    public class MyCollection<T> : ICollection<T>, ICollection where T : class, ICloneable
    {
        private class Node
        {
            public T Data;
            public Node Previous;
            public Node Next;
        }

        private Node first;
        private Node last;
        private Node free;
        private int version;

        public int Count { get; private set; }
        public int Length { get { return Count; } }
        public int Capacity { get; private set; }
        public bool IsReadOnly { get { return false; } }
        bool ICollection.IsSynchronized { get { return false; } }
        object ICollection.SyncRoot { get { return this; } }

        public MyCollection() : this(0) { }

        public MyCollection(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            for (int i = 0; i < capacity; i++)
            {
                Node node = new Node();
                node.Next = free;
                free = node;
            }
            Capacity = capacity;
        }

        public MyCollection(MyCollection<T> other) : this(other.Capacity)
        {
            foreach (T element in other)
                Add(element);
        }

        public virtual T this[int index]
        {
            get { return GetNode(index).Data; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                GetNode(index).Data = value;
                version++;
            }
        }

        private Node GetNode(int index)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (index < Count / 2)
            {
                Node node = first;
                for (int i = 0; i < index; i++)
                    node = node.Next;
                return node;
            }
            else
            {
                Node node = last;
                for (int i = Count - 1; i > index; i--)
                    node = node.Previous;
                return node;
            }
        }

        private Node GetFreeNode(T element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            Node node;
            if (free == null)
            {
                node = new Node();
                Capacity++;
            }
            else
            {
                node = free;
                free = free.Next;
                node.Next = null;
            }
            node.Data = element;
            return node;
        }

        private void InsertAfterNode(Node previous, T element)
        {
            Node node = GetFreeNode(element);
            node.Previous = previous;
            if (previous == null)
            {
                node.Next = first;
                first = node;
            }
            else
            {
                node.Next = previous.Next;
                previous.Next = node;
            }
            if (node.Next == null)
                last = node;
            else
                node.Next.Previous = node;
            Count++;
            version++;
        }

        public virtual void Add(T item)
        {
            InsertAfterNode(last, item);
        }

        public virtual void Add(params T[] elements)
        {
            foreach (T item in elements)
                Add(item);
        }

        public virtual bool InsertAfter(Predicate<T> match, T element)
        {
            for (Node node = first; node != null; node = node.Next)
                if (match(node.Data))
                {
                    InsertAfterNode(node, element);
                    return true;
                }
            return false;
        }

        public T Find(Predicate<T> match)
        {
            foreach (T element in this)
                if (match(element))
                    return element;
            return null;
        }

        public bool Contains(T item)
        {
            return Find(element => object.Equals(element, item)) != null;
        }

        public virtual bool Remove(T item)
        {
            int index = 0;
            for (Node node = first; node != null; node = node.Next, index++)
                if (object.Equals(node.Data, item))
                    return RemoveAt(index);
            return false;
        }

        public int Remove(params T[] elements)
        {
            int removed = 0;
            foreach (T item in elements)
                if (Remove(item))
                    removed++;
            return removed;
        }

        public virtual bool RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                return false;

            Node node = GetNode(index);
            if (node.Previous == null)
                first = node.Next;
            else
                node.Previous.Next = node.Next;

            if (node.Next == null)
                last = node.Previous;
            else
                node.Next.Previous = node.Previous;

            node.Data = null;
            node.Previous = null;
            node.Next = free;
            free = node;
            Count--;
            version++;
            return true;
        }

        public virtual void Clear()
        {
            first = null;
            last = null;
            free = null;
            Count = 0;
            Capacity = 0;
            version++;
        }

        public MyCollection<T> ShallowCopy()
        {
            return new MyCollection<T>(this);
        }

        public MyCollection<T> DeepClone()
        {
            MyCollection<T> clone = new MyCollection<T>(Capacity);
            foreach (T item in this)
                clone.Add((T)item.Clone());
            return clone;
        }

        public void Sort(Comparison<T> comparison)
        {
            for (Node node = first; node != null; node = node.Next)
                for (Node next = node.Next; next != null; next = next.Next)
                    if (comparison(node.Data, next.Data) > 0)
                    {
                        T value = node.Data;
                        node.Data = next.Data;
                        next.Data = value;
                    }
            version++;
        }

        public IEnumerable<T> Reverse()
        {
            for (Node node = last; node != null; node = node.Previous)
                yield return node.Data;
        }

        public void CopyTo(T[] array, int index)
        {
            ((ICollection)this).CopyTo(array, index);
        }

        void ICollection.CopyTo(Array array, int index)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));
            if (array.Rank != 1 || array.GetLowerBound(0) != 0)
                throw new ArgumentException("Нужен одномерный массив с начальным индексом 0.");
            if (index < 0 || index > array.Length || Count > array.Length - index)
                throw new ArgumentOutOfRangeException(nameof(index));
            foreach (T item in this)
                array.SetValue(item, index++);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new ListEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private class ListEnumerator : IEnumerator<T>
        {
            private readonly MyCollection<T> owner;
            private readonly int initialVersion;
            private bool started;
            private Node node;

            public ListEnumerator(MyCollection<T> owner)
            {
                this.owner = owner;
                initialVersion = owner.version;
            }

            public T Current
            {
                get
                {
                    CheckVersion();
                    if (node == null)
                        throw new InvalidOperationException("Перечислитель не указывает на элемент.");
                    return node.Data;
                }
            }

            object IEnumerator.Current { get { return Current; } }

            public bool MoveNext()
            {
                CheckVersion();
                if (!started)
                {
                    node = owner.first;
                    started = true;
                }
                else if (node != null)
                    node = node.Next;
                return node != null;
            }

            public void Reset()
            {
                CheckVersion();
                started = false;
                node = null;
            }

            public void Dispose() { }

            private void CheckVersion()
            {
                if (initialVersion != owner.version)
                    throw new InvalidOperationException("Коллекция изменилась во время перебора.");
            }
        }
    }
}
