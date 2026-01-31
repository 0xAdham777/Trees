using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    public  class BinnaryTree<T>
    {
        public BinnaryTreeNode<T> Root { get;private set; }
        public BinnaryTree(BinnaryTreeNode<T> root)
        {
            this.Root = root;
        }

        public BinnaryTree()
        {
            this.Root = null;
        }
    }
}
