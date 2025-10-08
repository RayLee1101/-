using _04.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<List<int>> lists = new List<List<int>>();
            Console.Write("請輸入一個二微陣列：");
            string[] input = Console.ReadLine().Replace("[[","").Replace("]]", "").Split(new String[] {"],["},StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine("數字地圖：");
            foreach (string inputItem in input)
            {
                string[] str = inputItem.Split(',');
                List<int> ints = new List<int>();
                Console.WriteLine("          [ " + inputItem + " ]");
                foreach (string strItem in str)
                {
                    ints.Add(Convert.ToInt32(strItem));
                }
                lists.Add(ints);
            }
            List<List<Graph>> list = new List<List<Graph>>();
            for (int i = 0; i < lists.Count; i++)
            {
                List<Graph> item = new List<Graph>();
                for (int j = 0; j < lists[i].Count; j++)
                {
                    Graph g = new Graph(lists[i][j]);
                    item.Add(g);
                    if (i > 0)
                    {
                        list[i - 1][j].down = g;
                    }
                    if (j > 0)
                    {
                        item[j - 1].right = g;
                    }
                }
                list.Add(item);
            }
            List<List<int>> ans = new List<List<int>>();
            list[0][0].search(ans);
            Console.ReadLine();
        }
    }
}
