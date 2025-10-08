using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q4
{
    class Program
    {
        static List<int> top, middle, bottom;

        static void Main(string[] args)
        {
            string con = "1";
            while(con == "1")
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("    <1>輸入模型資料：");
                Console.WriteLine("    <2>計算平均相似度：");
                Console.WriteLine("    <3>顯示各資料相似度：");
                Console.Write("請選擇：");
                switch(Console.ReadLine())
                {
                    case "1":
                        Console.WriteLine();
                        Console.Write("輸入模型資料，總筆數為：");
                        int count = Convert.ToInt32(Console.ReadLine());
                        var range = Enumerable.Range(0, count);
                        Console.WriteLine();
                        Console.WriteLine("    序列(x軸): " + string.Join(" ", range.Select(x => x.ToString().PadLeft(2, ' '))));
                        Console.Write("數值串列(上限): ");
                        top = Console.ReadLine().Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                        Console.Write("數值串列(中心): ");
                        middle = Console.ReadLine().Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                        Console.Write("數值串列(下限): ");
                        bottom = Console.ReadLine().Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                        break;
                    case "2":
                        Console.WriteLine();
                        Console.Write("請輸入「資料串列」檔名：");
                        string fileName = Console.ReadLine();
                        string data = System.IO.File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + "\\" + fileName);
                        List<int> list = data.Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                        List<double> avgList = new List<double>();
                        list.ForEach(x =>
                        {
                            int index = avgList.Count;
                            if (top[index] <= x || bottom[index] >= x)
                            {
                                avgList.Add(0);
                            } else
                            {
                                double a = 0, b = 0;
                                if (x > middle[index])
                                {
                                    a = top[index] - x;
                                    b = top[index] - middle[index];
                                } else
                                {
                                    a = x - bottom[index];
                                    b = middle[index] - bottom[index];
                                }
                                avgList.Add(a / b);
                            }
                        });
                        Console.WriteLine();
                        Console.WriteLine($"平均相似度為：" + Math.Round(avgList.Average() * 1000000) / 1000000);
                        break;
                    case "3":
                        Console.WriteLine();
                        Console.Write("請輸入「資料串列」檔名：");
                        fileName = Console.ReadLine();
                        data = System.IO.File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + "\\" + fileName);
                        list = data.Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                        avgList = new List<double>();
                        list.ForEach(x =>
                        {
                            int index = avgList.Count;
                            if (top[index] <= x || bottom[index] >= x)
                            {
                                avgList.Add(0);
                            }
                            else
                            {
                                double a = 0, b = 0;
                                if (x > middle[index])
                                {
                                    a = top[index] - x;
                                    b = top[index] - middle[index];
                                }
                                else
                                {
                                    a = x - bottom[index];
                                    b = middle[index] - bottom[index];
                                }
                                avgList.Add(a / b);
                            }
                        });
                        Console.WriteLine();
                        Console.WriteLine($"平均相似度為：" + string.Join(" ", avgList));
                        break;
                }
                Console.WriteLine();
                Console.Write("繼續：請按1，結束：請按0：");
                con = Console.ReadLine();
            }
        }
    }
}
