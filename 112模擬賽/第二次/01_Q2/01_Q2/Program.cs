using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_Q2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入數列：");
                string input = Console.ReadLine();
                if (input == "EXIT") break;
                int[] ints = input.Split(',').Select(x => int.Parse(x)).ToArray();
                Console.Write("請輸入節點A：");
                int num1 = int.Parse(Console.ReadLine());
                Console.Write("請輸入節點B：");
                int num2 = int.Parse(Console.ReadLine());
                Node node = new Node(ints[0]);
                for (int i = 1; i < ints.Length; i++)
                    node.add(ints[i]);
                int length = node.search(num1, num2);
                Console.WriteLine("節點A到節點B的距離為：" + length);
            }
        }
    }
}
