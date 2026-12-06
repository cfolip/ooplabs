using System;
using OopModels;

namespace Lab12
{
    public class StateHashTable
    {
        private enum Cell { Empty, Occupied, Deleted }
        private readonly Cell[] cells;
        private readonly int[] keys;
        private readonly State[] values;

        public StateHashTable(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            cells = new Cell[capacity];
            keys = new int[capacity];
            values = new State[capacity];
        }

        private int Hash(int key)
        {
            int index = key % cells.Length;
            if (index < 0)
                index += cells.Length;
            return index;
        }

        private int Search(int key)
        {
            int index = Hash(key);
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[index] == Cell.Empty)
                    return -1;
                if (cells[index] == Cell.Occupied && keys[index] == key)
                    return index;
                index = (index + 1) % cells.Length;
            }
            return -1;
        }

        public State Find(int key)
        {
            int index = Search(key);
            return index < 0 ? null : values[index];
        }

        public bool Add(int key, State value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));
            if (Search(key) >= 0)
                return false;

            int index = Hash(key);
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[index] != Cell.Occupied)
                {
                    cells[index] = Cell.Occupied;
                    keys[index] = key;
                    values[index] = value;
                    return true;
                }
                index = (index + 1) % cells.Length;
            }
            return false;
        }

        public bool Remove(int key)
        {
            int index = Search(key);
            if (index < 0)
                return false;
            cells[index] = Cell.Deleted;
            values[index] = null;
            return true;
        }

        public void Print()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                Console.Write(i + ": ");
                if (cells[i] == Cell.Occupied)
                    Console.WriteLine(keys[i] + " -> " + values[i]);
                else if (cells[i] == Cell.Deleted)
                    Console.WriteLine("удалено");
                else
                    Console.WriteLine("пусто");
            }
        }
    }
}
