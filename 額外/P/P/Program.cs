using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace P
{
    internal class tree
    {
        tree left = null;
        tree right = null;
        int val = 0;
        public tree(int v)
        {
            this.val = v;
        }
        
        public void Add(int v)
        {
            if(left  == null)
            {
                left = new tree(v);
            }
            else if(right == null)
            {
                right = new tree(v);
            }
        }

        public void check()
        {

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            for(int i = 0; i < number; i++)
            {

            }
        }
    }
}
