using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int process_num = 0;
            do
            {
                Console.Write("請輸入行程processes數量(MAX 5)：");
                process_num = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("");
            } while (process_num > 5);
            Console.WriteLine("請輸入每個行程的執行時間burst_time...");
            int[] burst_time = new int[process_num];
            int all = 0;
            for(int i = 1; i <= process_num; i++)
            {
                Console.Write($"P{i}：");
                burst_time[i - 1] = Convert.ToInt32(Console.ReadLine());
                all += burst_time[i - 1];
            }
            Console.Write("\n請輸入時間配額time_quantum：");
            int time_quantum = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n各行程processes執行順序為...");
            
            int[] wait = new int[process_num];
            int wait_n = 0;
            
            while(all > 0)
            {
                for(int i = 0; i < burst_time.Length; i++)
                {    
                    if (burst_time[i] > 0)
                    {
                        Console.Write(wait_n.ToString("00") + ":");
                        Console.Write("P" + (i + 1) + "   ");
                        for (int k = 0; k < wait.Length; k++)
                        {
                            if (burst_time[k] > 0 && k != i)
                            {
                                wait[k] += (burst_time[i] < time_quantum)? burst_time[i] : time_quantum;
                            }
                        }
                        if (burst_time[i] < time_quantum)
                        {
                            all -= burst_time[i];
                            wait_n += burst_time[i];
                            burst_time[i] = 0;
                        }
                        else
                        {
                            all -= time_quantum;
                            wait_n += time_quantum;
                            burst_time[i] -= time_quantum;
                        }
                    }
                }
            }
            Console.WriteLine(wait_n + "\n");
            for(int i =0; i < process_num; i++)
            {
                Console.Write($"P{i + 1}等待時間：" + wait[i] + "    ");
            }
            Console.Read();
        }
    }
}
