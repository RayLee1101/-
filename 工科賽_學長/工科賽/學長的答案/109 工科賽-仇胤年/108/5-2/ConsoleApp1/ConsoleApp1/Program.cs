using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入大地遊戲關卡文字檔檔名：");
            string filename = Console.ReadLine();
            Console.WriteLine($"你輸入檔名為 '{filename}'");
            Console.WriteLine("大地遊戲關卡文字檔內容為：");
            string data = System.IO.File.ReadAllText(filename);
            Console.WriteLine(data);
            string[] row = data.Split('\n');
            int n = Convert.ToInt32(row[0]);

            double[,] m = new double[n,n];
            for(int i = 0; i < n; i++)
            {
                string[] a = row[i+1].Split(' ');
                for (int j = 0; j <= n-1; j++)
                {
                    m[i, j] = Convert.ToDouble(a[j]);
                    if (m[i, j] == 0)
                    {
                        m[i, j] = 1e9;
                    }
                }
            }
            string last = row[row.Length - 1];
            string[] c = last.Split(' ');
            int from = Convert.ToInt32(c[0])-1;
            int to = Convert.ToInt32(c[1])-1;

            double[] d = new double[n];
            int[] p = new int[n];
            bool[] vist = new bool[n];
            for(int i = 0; i < n; i++)
            {
                d[i] = 1e9;
                vist[i] = false;
            }

            d[from] = 0;
            p[from] = from;
            for(int k = 0; k < n; k++)
            {
                int a = -1;double min = 1e9;
                for(int i = 0; i < n; i++)
                {
                    if (d[i] < min && !vist[i])
                    {
                        min = d[i];
                        a = i;
                    }
                }

                if (a == -1)
                {
                    break;
                }

                vist[a] = true;
                for(int b = 0; b < n; b++)
                {
                    if (d[a] + m[a,b] < d[b] && !vist[b])
                    {
                        d[b] = d[a] + m[a, b];
                        p[b] = a;
                    }
                }
            }
            find(p, to);
            o.Reverse();
            string os = String.Join(" -> ", o);
            Console.WriteLine($"最快的闖關路線[{from+1} -> {to+1}]：{os} (路途險峻程度 {d[to]})");
            Console.ReadKey();

        }
        static List<int> o = new List<int>();
        public static void find(int[] p,int x)
        {
            o.Add(x+1);
            if (p[x] != x)
            {
                find(p, p[x]);
            }
        }
    }
}
