using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace 廖廷安_Q5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("步驟1，請輸入檔案1的名稱：");
            string fileName1 = Console.ReadLine();
            Console.Write("       請輸入檔案2的名稱：");
            string fileName2 = Console.ReadLine();
            Console.WriteLine();
            FileStream fileStream = new FileStream(AppDomain.CurrentDomain.BaseDirectory + "\\" + fileName1, FileMode.Open);
            StreamReader reader = new StreamReader(fileStream, Encoding.Default);
            string line = reader.ReadLine();
            List<List<int>> data1 = new List<List<int>>();
            while (line != null)
            {
                line = line.Replace(" ", "");
                data1.Add(line.ToCharArray().Select(x => Convert.ToInt32(x.ToString() + "")).ToList());
                line = reader.ReadLine();
            }
            reader.Dispose();
            fileStream.Close();
            fileStream = new FileStream(AppDomain.CurrentDomain.BaseDirectory + "\\" + fileName2, FileMode.Open);
            reader = new StreamReader(fileStream, Encoding.Default);
            line = reader.ReadLine();
            List<List<int>> data2 = new List<List<int>>();
            while (line != null)
            {
                line = line.Replace(" ", "");
                data2.Add(line.ToCharArray().Select(x => Convert.ToInt32(x.ToString())).ToList());
                line = reader.ReadLine();
            }

            List<int> y1 = data1.Select(x => x.Count(y => y == 0) + 1).ToList();
            List<int> x1 = new List<int>();
            for (int i = 0; i < 32; i++)
            {
                int sum = 1;
                for (int j = 0; j < 32; j++)
                {
                    if (data1[j][i] == 0)
                    {
                        sum += 1;
                    }
                }
                x1.Add(sum);
            }

            List<int> y2 = data2.Select(x => x.Count(y => y == 0) + 1).ToList();
            List<int> x2 = new List<int>();
            for (int i = 0; i < 32; i++)
            {
                int sum = 1;
                for (int j = 0; j < 32; j++)
                {
                    if (data2[j][i] == 0)
                    {
                        sum += 1;
                    }
                }
                x2.Add(sum);
            }

            Console.WriteLine("步驟2，y軸投影（累計水平）：");
            Console.WriteLine($"{fileName1}:(座標元素/投影量)");
            var range = Enumerable.Range(0, 32).Select(x => x.ToString().PadLeft(2, ' ')).ToList();
            Console.WriteLine(string.Join(" ", range));
            Console.WriteLine(string.Join(" ", y1.Select(x => x.ToString().PadLeft(2, ' '))));

            Console.WriteLine($"{fileName2}:(座標元素/投影量)");
            Console.WriteLine(string.Join(" ", range));
            Console.WriteLine(string.Join(" ", y2.Select(x => x.ToString().PadLeft(2, ' '))));

            Console.WriteLine("       x軸投影（累計垂直）：");
            Console.WriteLine($"{fileName1}:(座標元素/投影量)");
            Console.WriteLine(string.Join(" ", range));
            Console.WriteLine(string.Join(" ", x1.Select(x => x.ToString().PadLeft(2, ' '))));

            Console.WriteLine($"{fileName2}:(座標元素/投影量)");
            Console.WriteLine(string.Join(" ", range));
            Console.WriteLine(string.Join(" ", x2.Select(x => x.ToString().PadLeft(2, ' '))));
            Console.WriteLine();

            Console.WriteLine("步驟3，y軸之二個圖形各座標元素的相似度:(座標元素/相似度)");
            var range2 = Enumerable.Range(0, 16).ToList();
            Console.WriteLine(string.Join(" ", range2.Select(x => x.ToString().PadLeft(5, ' '))));
            Console.WriteLine(string.Join(" ", y1.Take(16).Select((x, index) => Math.Round((double)Math.Min(x, y2[index]) / (double)Math.Max(x, y2[index]), 3).ToString("0.000"))));
            Console.WriteLine(string.Join(" ", range2.Select(x => (x + 16).ToString().PadLeft(5, ' '))));
            Console.WriteLine(string.Join(" ", y1.Skip(16).Take(16).Select((x, index) => Math.Round((double)Math.Min(x, y2[index + 16]) / (double)Math.Max(x, y2[index + 16]), 3).ToString("0.000"))));

            Console.WriteLine("       x軸之二個圖形各座標元素的相似度:(座標元素/相似度)");
            Console.WriteLine(string.Join(" ", range2.Select(x => x.ToString().PadLeft(5, ' '))));
            Console.WriteLine(string.Join(" ", x1.Take(16).Select((x, index) => Math.Round((double)Math.Min(x, x2[index]) / (double)Math.Max(x, x2[index]), 3).ToString("0.000"))));
            Console.WriteLine(string.Join(" ", range2.Select(x => (x + 16).ToString().PadLeft(5, ' '))));
            Console.WriteLine(string.Join(" ", x1.Skip(16).Take(16).Select((x, index) => Math.Round((double)Math.Min(x, x2[index + 16]) / (double)Math.Max(x, x2[index + 16]), 3).ToString("0.000"))));
            Console.WriteLine();

            var xx = x1.Select((x, index) => (double)Math.Min(x, x2[index]) / (double)Math.Max(x, x2[index])).ToList().Average();
            var yy = y1.Select((x, index) => (double)Math.Min(x, y2[index]) / (double)Math.Max(x, y2[index])).ToList().Average();
            Console.WriteLine($"步驟4，求平均相似度:垂直投影:{Math.Round(xx, 3).ToString("0.000")}, 水平投影:{Math.Round(yy, 3).ToString("0.000")}");
            Console.WriteLine();
            Console.WriteLine($"步驟5，2字元相似度:{Math.Round(xx * yy, 5).ToString("0.00000")}");
            Console.ReadLine();
        }
    }
}
