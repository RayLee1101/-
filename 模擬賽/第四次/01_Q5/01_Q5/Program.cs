using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_Q5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>() { 0,0,0,0,0,0,0,0 };
            int Front = 0, Rear = 0;
            bool run = true;
            while (run)
            {
                Console.Write("請輸入欲操作的動作編號(1.清空Queue 2.enQueue 3.deQueue 4.displayQueue 5.Exit)：");
                int mode = Convert.ToInt32(Console.ReadLine());
                switch (mode)
                {
                    case 1:
                        list = list.Select(x => x = 0).ToList();
                        break;
                    case 2:
                        Console.Write("請輸入欲加入的數字：");
                        int input = Convert.ToInt32(Console.ReadLine());
                        if (list[Rear] == 0)
                        {
                            list[Rear] = input;
                            Rear = (Rear + 1) % 8;
                            Console.WriteLine("欲加入的數字：" + input);
                        }
                        else
                        {
                            Console.WriteLine("Queue is Full");
                            Console.WriteLine("欲加入的數字：" + input);
                        }
                        break;
                    case 3:
                        if (list[Front] != 0)
                        {
                            Console.WriteLine("Deleted value = " + list[Front]);
                            list[Front] = 0;
                            Front = (Front + 1) % 8;
                        }
                        else
                            Console.WriteLine("Queue is Empty");
                        break;
                    case 4:
                        if(!list.All(x => x == 0))
                        {
                            Console.Write("Elements in the circular queue are：");
                            for(int i = Front; i < Front + 8; i++)
                                if (list[i % 8] != 0) Console.Write(list[i % 8] + " ");
                            Console.WriteLine();
                        }
                        else
                            Console.WriteLine("Queue is Empty");
                        break;
                    case 5:
                        run = false;
                        break;
                }
            }
        }
    }
}
