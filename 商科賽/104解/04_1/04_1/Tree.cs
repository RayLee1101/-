using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_1
{
    internal class Tree
    {
        int val = 0;
        Tree left = null;
        Tree right = null;
        public Tree(int v)
        {
            this.val = v;
        }
        public void Add_Item(int v)
        {
            if(v > this.val)
            {
                if(right == null)
                    right = new Tree(v);
                else
                    right.Add_Item(v);
            }
            else
            {
                if (left == null)
                    left = new Tree(v);
                else
                    left.Add_Item(v);
            }
        }
        public List<int> search()
        {
            List<int> res = new List<int>();
            if (left != null)
            {
                foreach(int v in left.search())
                    res.Add(v);
            }
            if (right != null)
            {
                foreach (int v in right.search())
                    res.Add(v);
            }
            res.Add(this.val);
            return res;
        }
    }
}
