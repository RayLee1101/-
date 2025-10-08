using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 廖廷安_Q3
{
    class Program
    {
        static int n = 0;
        static List<List<int>> results;

        static void Main(string[] args)
        {
            results = new List<List<int>>();
            while (true)
            {
                string input = Console.ReadLine();
                n = Convert.ToInt32(input);
                var nums = Enumerable.Range(1, n).ToList();
                nums.Reverse();
                results = new List<List<int>>();
                getResult(new List<List<int>>() { nums, new List<int>(), new List<int>() }, 0);
                input = Console.ReadLine();
                while (input != "0")
                {
                    var inputNum = input.Split(' ').Select(x => Convert.ToInt32(x.ToString())).ToList();
                    inputNum.Reverse();
                    bool same = results.Any(x => x.Select((y, index) => y == inputNum[index]).All(y => y));
                    string output = same ? "YES!" : "NO!";
                    Console.WriteLine(output);
                    input = Console.ReadLine();
                }
            }
        }

        static void getResult(List<List<int>> data, int curr)
        {
            if (curr == 0 || curr == 1)
            {
                List<List<int>> dd = new List<List<int>>();
                data.ForEach(x =>
                {
                    List<int> ddd = new List<int>();
                    x.ForEach(y => ddd.Add(y));
                    dd.Add(ddd);
                });
                var count = data[curr].Count;
                getResult(data, curr - 1);
                while (count > 0)
                {
                    var d = dd[curr][count - 1];
                    dd[curr].RemoveAt(count - 1);
                    dd[curr + 1].Add(d);
                    getResult(dd, curr + 1);
                    count = dd[curr].Count;
                }
            }
            if (data[2].Count == n)
            {
                bool same = results.Any(x => x.Select((y, index) => y == data[2][index]).All(y => y));
                if (!same)
                {
                    results.Add(data[2]);
                }
            }
            else if (curr == 2)
            {
                getResult(data, curr - 1);
            }
        }
    }
}
