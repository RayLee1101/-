using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var in1Stream = new StreamReader("in1.txt");
            var in2Stream = new StreamReader("in2.txt");
            var outputStream = new StreamWriter("out.txt");
            var streamArray = new List<StreamReader> { in1Stream, in2Stream };
            streamArray.ForEach(x =>
            {
                var count = int.Parse(x.ReadLine());
                for (int i = 0; i < count; i++)
                {
                    var temp = int.Parse(x.ReadLine());

                    Tree tree = new Tree();
                    x.ReadLine().Split(',').Select(z => z.toInt()).ToList().ForEach(z => tree.insert(z));
                    var result = tree.Postorder(tree.root).TrimEnd(',');
                    outputStream.WriteLine(result);
                    Console.WriteLine(result);
                }
                outputStream.WriteLine();
                Console.WriteLine();
                x.Close();
            });

            outputStream.Close();
            Console.ReadKey();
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
        public Node root = null;
        public string postorderPath = "";

        public void insert(int value)
        {
            var node = new Node();
            node.item = value;
            if (root == null)
                root = node;
            else
            {
                var currentNode = root;
                Node parent;
                while (true)
                {
                    parent = currentNode;
                    if (value < currentNode.item)
                    {
                        currentNode = currentNode.left;
                        if (currentNode == null)
                        {
                            parent.left = node;
                            return;
                        }
                    }
                    else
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
        }

        public String Postorder(Node root)
        {
            if (root != null)
            {
                Postorder(root.left);
                Postorder(root.right);
                postorderPath += root.item + ",";
            }
            return postorderPath;
        }
    }

    static class Extensions
    {
        public static int toInt(this object obj)
        {
            return Convert.ToInt32(obj);
        }
    }
}
