using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入運算式:");
                string data = Console.ReadLine();
                List<string> d = new List<string>();
                string l = "";
                for (int i = 0; i <= data.Length - 1; i++)
                {
                    if (data[i] == '+' || data[i] == '-' || data[i] == '*' || data[i] == '/')
                    {
                        d.Add(l);
                        d.Add(data[i]+"");
                        l = "";
                    }
                    else
                    {
                        l += data[i];
                    }
                }
                d.Add(l);
                while(d.Count != 1){
                    List<string> d2 = new List<string>();
                    bool c = false;
                    for (int i = 0; i <= d.Count - 1; i++)
                    {
                        if (d[i] == "+")
                        {
                            double r = Convert.ToDouble(d[i - 1]) + Convert.ToDouble(d[i + 1]);
                            d.RemoveRange(0,i+2);
                            d2.RemoveAt(i-1);
                            d2.Add(r+"");
                            d2.AddRange(d);
                            c = true;
                            break;
                        }
                        else if (d[i] == "-")
                        {
                            double r = Convert.ToDouble(d[i - 1]) - Convert.ToDouble(d[i + 1]);
                            d.RemoveRange(0, i + 2);
                            d2.RemoveAt(i - 1);
                            d2.Add(r + "");
                            d2.AddRange(d);
                            c = true;
                            break;
                        }
                        else
                        {
                            d2.Add(d[i]);
                        }
                    }
                    d = d2;
                    d2 = new List<string>();
                    if(c){
                        continue;
                    }
                    for (int i = 0; i <= d.Count - 1; i++)
                    {
                        if (d[i] == "*")
                        {
                            double r = Convert.ToDouble(d[i - 1]) * Convert.ToDouble(d[i + 1]);
                            d.RemoveRange(0, i + 2);
                            d2.RemoveAt(i - 1);
                            d2.Add(r + "");
                            d2.AddRange(d);
                            break;
                        }
                        else if (d[i] == "/")
                        {
                            double r = Convert.ToDouble(d[i - 1]) / Convert.ToDouble(d[i + 1]);
                            d.RemoveRange(0, i + 2);
                            d2.RemoveAt(i - 1);
                            d2.Add(r + "");
                            d2.AddRange(d);
                            break;
                        }
                        else
                        {
                            d2.Add(d[i]);
                        }
                    }
                    d = d2;
                    d2 = new List<string>();
                }
                Console.WriteLine("結果:" + d[0]);
            }
        }
    }
}
