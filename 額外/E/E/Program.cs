using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E
{
    internal class Program
    {
        //internal class Item
        //{
        //    public int val = 0;
        //    public int num = 0;
        //    public Item(int v, int n)
        //    {
        //        this.val = v; this.num = n;
        //    }
        //}
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            for(int i = 0; i< number; i++)
            {
                Dictionary<int,int> value = new Dictionary<int, int>() { };
                List<int> input = Console.ReadLine().Replace("[", "").Replace("]", "").Split(',').Select(x => int.Parse(x)).ToList();
                int length = input.Count();
                foreach(int val in input)
                {
                    if (value.ContainsKey(val))
                        value[val]++;
                    else
                        value.Add(val, 1);
                }
                List<int> result = new List<int>();
                foreach (KeyValuePair<int, int> val in value)
                {
                    if(val.Value * 3 > length)
                        result.Add(val.Key);
                }
                result.Sort();
                Console.WriteLine("[" + string.Join(",", result) + "]");
                //List<int> data = new List<int>();
                //List<int> input = Console.ReadLine().Replace("[", "").Replace("]", "").Split(',').Select(x => int.Parse(x)).ToList();
                //int count = input.Count();
                //foreach(int x in input)
                //{
                //    if(data.IndexOf(x) == -1)
                //    {
                //        int num = input.Count(c => c == x);
                //        if(num * 3 > count)
                //            data.Add(x);
                //    }
                //}
                //Console.WriteLine("[" + string.Join(",", data)  +"]");
            }
        }
    }
}
