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
            Console.Write("請輸入中置表示法：");
            string input = Console.ReadLine().Replace(" ","");
            List<char> lists = new List<char>();
            List<List<char>> val = new List<List<char>>()
            {
                new List<char> { '(' },
                new List<char> { '+', '-' },
                new List<char> { '*', '/' },
            };
            string output = "";
            foreach (char c in input)
            {
                int number = 0;
                if(int.TryParse(c.ToString(), out number))
                {
                    output += c;
                }
                else if(c == ')')
                {
                    for(int i = lists.Count - 1; i >= 0; i--)
                    {
                        if (lists[i] != '(')
                        {
                            output += lists[i];
                            lists.RemoveAt(i);
                        }
                        else
                        {
                            lists.RemoveAt(i);
                            break;
                        }
                    }
                }
                else
                {
                    int num1 = 0;
                    for (int i = 0; i < val.Count; i++)
                        if (val[i].IndexOf(c) != -1) num1 = i;
                    for(int i = lists.Count - 1;i >= 0; i--)
                    {
                        int num2 = 0;
                        for (int j = 0; j < val.Count; j++)
                            if (val[j].IndexOf(lists[i]) != -1) num2 = j;
                        if(num1 <= num2)
                        {
                            output += lists[i];
                            lists.RemoveAt(i);
                        }
                        else
                        {
                            break;
                        }
                    }
                    lists.Add(c);
                }
            }
            for(int i = lists.Count-1; i >= 0; i--)
            {
                output += lists[i];
            }
            Console.WriteLine("後置表示法為：" + output);
            Console.ReadKey();
        }
    }
}
