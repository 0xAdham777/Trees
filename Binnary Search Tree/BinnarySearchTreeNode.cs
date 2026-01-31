using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    public class BinnarySearchTreeNode<T> where T : IComparable<T>
    {

        public T Value { get; set; }
        public BinnarySearchTreeNode<T> Left { get; set; }
        public BinnarySearchTreeNode<T> Rghit { get; set; }

        public BinnarySearchTreeNode(T Value)
        {
            this.Value = Value;
            this.Left = null;
            this.Rghit = null;
        }

    }
}
