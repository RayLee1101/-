using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_Q2
{
    internal class Node
    {
        int value = 0;
        Node Lift = null;
        Node Right = null;
        public Node(int n) 
        {
            value = n;
        }
        public void add(int n)
        {
            if(n > value)
            {
                if (Right == null)
                    Right = new Node(n);
                else
                    Right.add(n);
            }
            else
            {
                if (Lift == null)
                    Lift = new Node(n);
                else
                    Lift.add(n);
            }
        }
        public int search(int n1, int n2)
        {
            int _n1 = 0, _n2 = 0;
            if(n1 > value && n2 > value)
            {
                return Right.search(n1, n2);
            }
            else if (n1 < value && n2 < value)
            {
                return Lift.search(n1, n2);
            }
            if (n1 > value)
                _n1 = Right.node_search(n1, 1);
            if (n1 < value)
                _n1 = Lift.node_search(n1, 1);
            if (n2 > value)
                _n2 = Right.node_search(n2, 1);
            if (n2 < value)
                _n2 = Lift.node_search(n2, 1);
            return _n1 + _n2;
        }
        public int node_search(int n, int num)
        {
            if (n == this.value)
            {
                return num;
            }
            else if(n < value)
            {
                return Lift.node_search(n, ++num);
            }
            else
            {
                return Right.node_search(n, ++num);
            }
        }
    }
}
