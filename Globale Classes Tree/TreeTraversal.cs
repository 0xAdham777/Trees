using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    public static class TreeTraversal
    {

        public static void InOrderTraversal<T>(BinnaryTreeNode<T> node)
        {
            if (node == null)
            {
                return;
            }
            InOrderTraversal(node.Left);
            Console.WriteLine(node.Value);
            InOrderTraversal(node.Right);
        }


        public static void PreOrderTraversal<T>(BinnaryTreeNode<T> node)
        {
            if (node == null)
            {
                return;
            }
            Console.WriteLine(node.Value);
            PreOrderTraversal(node.Left);
            PreOrderTraversal(node.Right);
        }

        public static void PostOrderTraversal<T>(BinnaryTreeNode<T> node)
        {
            if (node == null)
            {
                return;
            }
            PostOrderTraversal(node.Left);
            PostOrderTraversal(node.Right);
            Console.WriteLine(node.Value);
        }

        public static void LevelOrderTraversal<T>(BinnaryTreeNode<T> root)
        {
            //Breadth-First Search BFS
            if (root == null)
            {
                return;
            }

            Queue<BinnaryTreeNode<T>> queue = new Queue<BinnaryTreeNode<T>>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                BinnaryTreeNode<T> current = queue.Dequeue();

                Console.WriteLine(current.Value);

                if (current.Left != null)
                {
                    queue.Enqueue(current.Left);
                }
                if (current.Right != null)
                {
                    queue.Enqueue(current.Right);
                }
            }
        }

        public static void PrintTree<T>(BinnaryTreeNode<T> root, int space)
        {
            int COUNT = 10;  // Distance between levels
            if (root == null)
                return;

            space += COUNT;
            PrintTree(root.Right, space);

            Console.WriteLine();
            for (int i = COUNT; i < space; i++)
                Console.Write(" ");

            Console.WriteLine(root.Value);

            PrintTree(root.Left, space);
        }


    }


}
