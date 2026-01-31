using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree.Red_Black_Tree
{
     // Node definition for the Red-Black Tree
        // Make the Node class public to allow accessibility
        public class RedBlackNode
        {
            public int Value;
            public RedBlackNode Left, Right, Parent;
            public bool IsRed = true; // New nodes are red by default

            public RedBlackNode(int value)
            {
                Value = value;
            }
        }
   }
}
