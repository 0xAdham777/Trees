using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    public class BinnaryTreeNode<T>
    {
        public T Value { get; set; }
        public BinnaryTreeNode<T> Left { get; set; }
        public BinnaryTreeNode<T> Right { get; set; }
        public BinnaryTreeNode(T value)
        {
            this.Value = value;
            this.Left = null;
            this.Right = null;
        }
    }
}
