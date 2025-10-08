using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace _04.Properties
{
    internal class Graph
    {
        int data = 0;
        public Graph right = null;
        public Graph down = null;
        public Graph(int n)
        {
            data = n;
        }
        public void search()
        {
            List<string> list = new List<string>();
        }
        public List<int> right_search()
        {
            List<int> list = new List<int>();
            if (this.right != null)
            {
                List<int> right_list =  this.right.right_search();
                foreach(int i in right_list)
                {
                    list.Add(i);
                }
            }
            if (this.right != null)
            {
                List<int> right_list = this.right.right_search();
                right_list.Add(data);
            }
            return list;
        }
    }
}
