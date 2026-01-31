using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree.AVL_Tree
{
    public class AvlNode
    {
       
            public int Value { get; set; }
            public AvlNode Left { get; set; }
            public AvlNode Right { get; set; }
            public int Height { get; set; }

            public AvlNode(int value)
            {
                Value = value;
                Height = 1; // Initially, when a node is created, its height is set to 1.
            }
        
    }
}
