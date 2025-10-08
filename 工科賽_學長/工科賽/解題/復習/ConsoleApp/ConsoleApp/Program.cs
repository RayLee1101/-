using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.WriteLine("Input: ");
                var tree = new Tree();
                Console.ReadLine().Split(' ').Select(x => x.toInt()).ToList().ForEach(x=>
                {
                    tree.insert(x);
                });


                Console.WriteLine("Output: ");
                Console.WriteLine(tree.sort(tree.root));
                Console.WriteLine();
            }
        }
    }

    class Node
    {
        public Node left;
        public Node right;
        public int item;
    }

    class Tree
    {
        public string path = "";
        public Node root;

        public void insert(int value)
        {
            var node = new Node();
            node.item = value;
            if(root == null)
            {
                root = node;
                return;
            }

            var currentNode = root;
            Node parent;
            while(true)
            {
                parent = currentNode;
                if (value < currentNode.item)
                {
                    currentNode = currentNode.left;
                    if(currentNode == null)
                    {
                        parent.left = node;
                        return;
                    }
                } else
                {
                    currentNode = currentNode.right;
                    if (currentNode == null)
                    {
                        parent.right = node;
                        return;
                    }
                }
            }
        }

        public string sort(Node node)
        {
            if(node != null)
            {
                path += node.item + " ";
                sort(node.left);
                sort(node.right);
            }

            return path;
        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}
