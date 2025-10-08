using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static int[] top;
        static int[] center;
        static int[] bottom;
        static int n;
        static int[] d;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("      (1)輸入模型資料:");
                Console.WriteLine("      (2)計算平均相似度:");
                Console.WriteLine("      (3)顯示各資料相似度:");
                Console.Write("請選擇:");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
                if (a == 1)
                {
                    Console.Write("輸入模型資料，總比數為：");
                    n = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();
                    string o = "    序列(x軸):";
                    for (var i = 0; i <= n - 1; i++)
                    {
                        o += " " + i;
                    }
                    Console.WriteLine(o);
                    Console.Write("數值串列(上限):");
                    string t = Console.ReadLine();
                    top = f(t, n);
                    Console.Write("數值串列(中心):");
                    string c = Console.ReadLine();
                    center = f(c, n);
                    Console.Write("數值串列(下限):");
                    string b = Console.ReadLine();
                    bottom = f(b, n);
                }else if(a == 2)
                {
                    Console.Write("請輸入「資料串列」檔名:");
                    string file = Console.ReadLine();
                    string data = System.IO.File.ReadAllText(file);
                    d = f(data,n);
                    Console.Write("已開啟「資料串列」檔名:"+file);
                    double avg = 0;
                    for(int i = 0; i <= n - 1; i++)
                    {
                        int v = d[i];
                        if (v == center[i])
                        {
                            avg += 1 / n;

                        }
                        else
                        {
                            if (v > center[i] && v < top[i])
                            {
                                double d = Math.Abs(center[i] - top[i]);
                                avg += ((v-center[i])/d)/n;
                            }
                            else if (v < center[i] && v > bottom[i])
                            {
                                double d = Math.Abs(center[i] - bottom[i]);
                                avg += Math.Abs(((v - center[i]) / d) / n);
                            }
                        }
                    }
                    Console.WriteLine();
                    Console.WriteLine("平均相似度為 "+avg);
                    Console.WriteLine();
                }

                Console.Write("繼續：請按1，結束請按0：");
                int e = Convert.ToInt32(Console.ReadLine());
                if (e == 0)
                {
                    break;
                }
            }
            
        }

        static int[] f(string a,int n)
        {
            Regex r = new Regex("\\s{2,}");
            a = r.Replace(a," ");
            string[] b = a.Split(' ');
            int[] c = new int[n];
            for(int i = 0; i <= c.Length - 1; i++)
            {
                c[i] = Convert.ToInt32(b[i]);
            }
            return c;
        }
    }
}
