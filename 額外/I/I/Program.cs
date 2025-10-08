using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace I
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            for(int i = 0; i < number; i++)
            {
                List<int> res = new List<int>();
                string[] input = Console.ReadLine().Split(new[] { "],[" }, StringSplitOptions.None);
                List<List<int>> flower = new List<List<int>>();
                foreach(string str in input)
                {
                    List<int> list = str.Replace("[", "").Replace("]", "").Split(',').Select(x => int.Parse(x)).ToList();
                    flower.Add(list);
                }
                List<int> people = Console.ReadLine().Replace("[", "").Replace("]", "").Split(',').Select(x => int.Parse(x)).ToList();

                foreach (int p in people)
                {
                    int num = 0;
                    for(int f = 0; f < flower.Count; f++)
                    {
                        if (p >= flower[f][0] && p <= flower[f][1])
                        {
                            num++;
                        }
                    }
                    res.Add(num);
                }
                Console.WriteLine(string.Join(",", res));
            }
        }
    }
}
