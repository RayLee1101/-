using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;

namespace _05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter filename:");
            string url = Console.ReadLine();
            List<string> input = File.ReadAllText(url).Split('\n').ToList();
            if (input[input.Count - 1] == null)
            {
                input.Remove(" ");
            }
           
            List<List<double>> list1 = new List<List<double>>();
            List<List<double>> list2 = new List<List<double>>();
            string output;
            foreach(string input1 in input)
            {
                string[] s = input1.Split(new string[] { "  " }, StringSplitOptions.None);
                List<double> n = new List<double>();
                if (s[0] != "")
                {
                    foreach (string s2 in s)
                    { 
                         n.Add(Convert.ToDouble(s2));
                    }
                    list1.Add(n);
                }
            }
           
            Console.WriteLine("所輸入的對稱矩陣：");
            foreach (var item in list1)
            {
                output = "";
                foreach (var i in item)
                {
                    output = output + i.ToString("0.00  ");
                }
                Console.WriteLine(output);
            }
            bool state = true;
            while (state) { 
                list2.Clear();
                for (int i = 0; i < list1.Count; i++)
                {
                    List<double> list = new List<double>();
                    for (int j = 0; j < list1[i].Count; j++)
                    {
                        list.Add(list1[i][j]);
                    }
                    list2.Add(list);
                }
                for (int i = 0; i < list1.Count; i++)
                {
                    for (int j = 0; j < list1[i].Count; j++)
                    {
                        if (i != j)
                        {
                            double max = 0;
                            for (int k = 0; k < list1.Count; k++)
                            {
                                double num = Math.Min(list2[i][k], list2[k][j]);
                                if (num > Convert.ToDouble(max))
                                {
                                    max = num;
                                }
                            }
                            list1[i][j] = max;
                        }
                    }
                }
                state = false;
                for (int i = 0; i < list1.Count; i++)
                {
                    for (int j = 0; j < list1[i].Count; j++)
                    {
                        if (list1[i][j] != list2[i][j])
                        {
                            state = true;
                        }
                    }
                }
            }
            Console.WriteLine("\n經過幾次遞移律(Transitive Closure)運算後的對稱結果：");
            foreach (var item in list1)
            {
                output = "";
                foreach (var i in item)
                {
                    output = output + i.ToString("0.00  ");
                }
                Console.WriteLine(output);
            }
            Console.WriteLine("\n對稱矩陣的右上半每列最大值：");
            List<double> maxval = new List<double>();
            output = "";
            for(int i = 1; i < list1.Count; i++)
            {
                List<double> value = new List<double>();
                for(int j = 0;j < i; j++)
                {
                    value.Add(list1[j][i]);
                }
                maxval.Add(value.Max());
            }
            maxval.Sort();
            for(int i = maxval.Count - 1;i >= 0; i--)
            {
                output = output + maxval[i].ToString("0.00  ");
            }
            Console.WriteLine(output);
            Console.WriteLine("\n對稱矩陣的右上半每列最大值的排序(各值只出現一次)：");
            output = "";
            List<double> doubles = maxval.Distinct().ToList();
            for (int i = doubles.Count - 1; i >= 0; i--)
            {
                output = output + doubles[i].ToString("0.00  ");
            }
            Console.WriteLine(output);
            Console.Read();
        }
    }
}
