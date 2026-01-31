using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    public class BinnarySerachTree<T> where T : IComparable<T>
    {
        public BinnarySearchTreeNode<T> Root { get; private set; }

        public BinnarySerachTree()
        {
            Root = null;
        }

        public void Insert(T Value)
        {
            Root = Insert(Root, Value);
        }

        private BinnarySearchTreeNode<T> Insert(BinnarySearchTreeNode<T> Node , T Value)
        {
            if (Node == null)
            {
                return new BinnarySearchTreeNode<T>(Value);
            }

            else if (Value.CompareTo(Node.Value) < 0)
            {
                Node.Left = Insert(Node.Left, Value);
            }
            else if (Value.CompareTo(Node.Value) > 0)
            {
                Node.Rghit = Insert(Node.Rghit, Value);
            }

            return Node;
        }

        public bool IsExsist(T Value)
        {
            if (Root != null)
            {
                return IsExsist(Root,Value);
            }
            return false;
        }

        private bool IsExsist(BinnarySearchTreeNode<T> Node,T Value)
        {
            if (Value.CompareTo(Node.Value) == 0)
            {
                return true;
            }
            
            if (Value.CompareTo(Node.Value) < 0)
            {
                return IsExsist(Node.Left, Value);
            }
            else
            {
                return IsExsist(Node.Rghit, Value);
            }
            
          return false;
        }

    }
}
