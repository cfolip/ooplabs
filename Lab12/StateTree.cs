using System;
using OopModels;

namespace Lab12
{
    public class StateTree
    {
        private class Node
        {
            public State Data;
            public Node Left;
            public Node Right;

            public Node(State data) { Data = data; }
        }

        private Node root;

        public StateTree() { }

        public StateTree(State[] elements)
        {
            root = BuildBalanced(elements, 0, elements.Length);
        }

        private Node BuildBalanced(State[] items, int start, int size)
        {
            if (size == 0)
                return null;
            int leftSize = size / 2;
            int middle = start + leftSize;
            Node node = new Node(items[middle]);
            node.Left = BuildBalanced(items, start, leftSize);
            node.Right = BuildBalanced(items, middle + 1, size - leftSize - 1);
            return node;
        }

        public int CountLeaves() { return CountLeaves(root); }

        private int CountLeaves(Node node)
        {
            if (node == null)
                return 0;
            if (node.Left == null && node.Right == null)
                return 1;
            return CountLeaves(node.Left) + CountLeaves(node.Right);
        }

        public StateTree ToSearchTree()
        {
            StateTree tree = new StateTree();
            Transfer(root, tree);
            return tree;
        }

        private void Transfer(Node node, StateTree tree)
        {
            if (node == null)
                return;
            tree.root = Insert(tree.root, node.Data);
            Transfer(node.Left, tree);
            Transfer(node.Right, tree);
        }

        private Node Insert(Node node, State item)
        {
            if (node == null)
                return new Node(item);
            if (string.CompareOrdinal(item.Name, node.Data.Name) < 0)
                node.Left = Insert(node.Left, item);
            else
                node.Right = Insert(node.Right, item);
            return node;
        }

        public State FindInSearchTree(string name)
        {
            Node node = root;
            while (node != null)
            {
                int comparison = string.CompareOrdinal(name, node.Data.Name);
                if (comparison == 0)
                    return node.Data;
                if (comparison < 0)
                    node = node.Left;
                else
                    node = node.Right;
            }
            return null;
        }

        public void Print()
        {
            if (root == null)
                Console.WriteLine("Дерево пусто.");
            else
                Print(root, 0);
        }

        private void Print(Node node, int level)
        {
            if (node == null)
                return;
            Print(node.Right, level + 1);
            Console.WriteLine(new string(' ', level * 4) + node.Data);
            Print(node.Left, level + 1);
        }

        public void Clear() { root = null; }
    }
}
