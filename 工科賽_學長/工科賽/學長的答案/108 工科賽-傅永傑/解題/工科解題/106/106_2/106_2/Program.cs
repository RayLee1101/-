using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _106_2
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入行程processes數量(MAX 5)：");
                int n = int.Parse(Console.ReadLine());
                if (n > 5)
                    continue;
                List<int> process = new List<int>();
                List<int> times = new List<int>();
                Console.WriteLine();
                Console.WriteLine("請輸入每個行程的執行時間burse_time...");
                for (int i = 0; i < n; i++)
                {
                    Console.Write("P" + (i + 1).ToString() + "：");
                    process.Add(int.Parse(Console.ReadLine()));
                    times.Add(0);
                }
                Console.WriteLine();
                Console.Write("請輸入時間配額time_quantum：");
                int time_quantum = int.Parse(Console.ReadLine());
                int now = 0;
                int complete = 0;
                int count = 0;
                List<int> course = new List<int>();
                while (complete != process.Count)
                {
                    while (process[now] == 0)
                        now = now + 1 == process.Count ? 0 : now + 1;
                    process[now] -= 1;
                    course.Add(now);
                    for (int i = 0; i < times.Count; i++)
                    {
                        if (i != now && process[i] != 0)
                            times[i] += 1;
                    }
                    count += 1;
                    if (process[now] == 0)
                    {
                        now = now + 1 == process.Count ? 0 : now + 1;
                        count = 0;
                        complete += 1;
                    }
                    else if (count == time_quantum)
                    {
                        count = 0;
                        now = now + 1 == process.Count ? 0 : now + 1;
                    }
                }
                int last = 999;
                count = 0;
                for (int i = 0; i < course.Count; i++)
                {
                    if (last != course[i])
                    {
                        Console.Write(i.ToString().PadLeft(2, '0') + "：P" + (course[i] + 1).ToString() + "   ");
                        count = 0;
                    }
                    if (count == time_quantum)
                    {
                        Console.Write(i.ToString().PadLeft(2, '0') + "：P" + (course[i] + 1).ToString() + "   ");
                        count = 0;
                    }
                    last = course[i];
                    count += 1;
                }
                Console.Write(course.Count);
                Console.WriteLine();
                for (int i = 0; i < times.Count; i++)
                {
                    Console.Write($"P{i + 1}等待時間：" + times[i] + "  ");
                }
            }
        }
    }
}
