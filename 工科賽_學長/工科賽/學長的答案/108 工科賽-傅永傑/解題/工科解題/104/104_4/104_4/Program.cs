using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _104_4
{
    class Program
    {
        static List<int> l1 = new List<int>();
        static List<int> l2 = new List<int>();
        static List<int> l3 = new List<int>();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("       <1>輸入模型資料：");
                Console.WriteLine("       <2>計算平均相似度：");
                Console.WriteLine("       <3>顯示各資料相似度：");
                Console.Write("請選擇：");
                switch (Console.ReadLine())
                {
                    case "1":
                        ReadModel();
                        break;
                    case "2":
                        CalculateAverage(false);
                        break;
                    case "3":
                        CalculateAverage(true);
                        break;
                    default:
                        Console.WriteLine("無此項目");
                        break;
                }
                Console.WriteLine();
                Console.Write("繼續：請按1，結束：請按0：");
                if (Console.ReadKey().KeyChar.ToString() != "1")
                    break;
                Console.WriteLine();
            }
        }

        static void ReadModel()
        {
            l1 = new List<int>();
            l2 = new List<int>();
            l3 = new List<int>();
            Console.Write("輸入模型資料，總筆數為：");
            int n = int.Parse(Console.ReadLine());
            Console.Write("    序列< x軸>：");
            for (int i = 0; i < n; i++)
            {
                if(i < 10)
                    Console.Write(" " + i + " ");
                else
                    Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.Write("數值串列<上限>：");
            string[] a1 = Console.ReadLine().Split(' ');
            for (int i = 0; i < n; i++)
            {
                l1.Add(int.Parse(a1[i]));
            }
            Console.Write("數值串列<中心>：");
            a1 = Console.ReadLine().Split(' ');
            for (int i = 0; i < n; i++)
            {
                l2.Add(int.Parse(a1[i]));
            }
            Console.Write("數值串列<下限>：");
            a1 = Console.ReadLine().Split(' ');
            for (int i = 0; i < n; i++)
            {
                l3.Add(int.Parse(a1[i]));
            }
        }

        static void CalculateAverage(bool casewhat)
        {
            Console.Write("請輸入「資料串列」檔名：");
            string path = Console.ReadLine();
            Console.WriteLine("已開啟「資料串列」檔名：" + path);
            Console.WriteLine();
            StreamReader sr = new StreamReader(path);
            List<int> data = sr.ReadLine().Split(' ').Select(x => int.Parse(x)).ToList();
            List<double> samevalue = new List<double>();
            for (int i = 0; i < data.Count; i++)
            {
                if (data[i] > l2[i])
                {
                    if (data[i] >= l1[i])
                        samevalue.Add(0);
                    else
                    {
                        double variable = (double)1 / (l1[i] - l2[i]);
                        samevalue.Add(1 - (data[i] - l2[i]) * variable);
                    }
                    
                }
                else if (data[i] < l2[i])
                {
                    if (data[i] <= l3[i])
                        samevalue.Add(0);
                    else
                    {
                        double variable = (double)1 / (l2[i] - l3[i]);
                        samevalue.Add(1 - (l2[i] - data[i]) * variable);
                    }
                }
                else
                {
                    samevalue.Add(1);
                }
            } 
            if (casewhat)
                Console.WriteLine("各資料相似度為：" + String.Join(" ", samevalue));
            else
                Console.WriteLine("平均相似度為：" + samevalue.Average().ToString("0.000000"));
        }
    }
}
