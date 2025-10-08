using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ints = new int[]{ 5, 4, 6, 2, 1, 3, 8, 7, 9 };
            Tree tree = new Tree(ints[0]);
            for(int i = 1; i < ints.Length; i++)
            {
                tree.addItem(ints[i]);
            }
            Console.WriteLine("中序走訪方式（Inorder Traversal）\n" + tree.Inorder());
            Console.WriteLine("前序走訪方式（Preorder Traversal) \n" + tree.Preorder());
            Console.WriteLine("後序走訪方式（Postorder Traversal）\n" + tree.Postorder());
            Console.ReadLine();
        }
    }
}