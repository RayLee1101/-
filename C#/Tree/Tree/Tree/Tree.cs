using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    internal class Tree
    {
        public int data;
        public Tree left_ptr;
        public Tree right_ptr;

        public Tree(int i)
        {
            data = i;
        }
        public void addItem(int i)
        {
            if(i < data)
            {
                if (left_ptr != null)
                {
                    left_ptr.addItem(i);
                }
                else
                {
                    left_ptr = new Tree(i);
                }
            }
            else
            {
                if (right_ptr != null)
                {
                    right_ptr.addItem(i);
                }
                else
                {
                    right_ptr = new Tree(i);
                }
            }
        }
        public string Inorder()
        {
            string d = "";
            if (left_ptr != null)
            {
                d = d + left_ptr.Inorder() ;
            }
            d = d + this.data + " ";
            if(right_ptr != null)
            {
                d = d + right_ptr.Inorder();
            }
            return d;
        }
        public string Preorder()
        {
            string d = "";
            d = d + this.data + " ";
            if (left_ptr != null)
            {
                d = d + left_ptr.Preorder();
            }
            if (right_ptr != null)
            {
                d = d + right_ptr.Preorder();
            }
            return d;
        }
        public string Postorder()
        {
            string d = "";
            if (left_ptr != null)
            {
                d = d + left_ptr.Postorder();
            }
            
            if (right_ptr != null)
            {
                d = d + right_ptr.Postorder();
            }
            d = d + this.data + " ";
            return d;
        }
    }
}