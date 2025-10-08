
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace _04
{
    internal class Program
    {
        public static int num;
        public static int state;
        static void Main(string[] args)
        {
            int[] array = new int[5];
            int LeftId = 0;
            int RightId = 0;
            while (true)
            {
                start();
                if (state == 1)
                {
                    Console.Write("請輸入物件編號：");
                    string input = Console.ReadLine();
                    num = Convert.ToInt32(input);
                    bool s = true;
                    int length = 1;
                    for (int i = 0; i < 5; i++)
                    {
                        if (array[i] != 0)
                        {
                            length++;
                        }
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        if (array[i] == 0)
                        {
                            array[i] = num;
                            LeftId++;
                            s = false;
                            break;
                        }
                    }
                    if (length == 1)
                    {
                        LeftId = 0;
                    }
                    if (s)
                    {
                        Console.WriteLine("生產線滿了");
                        Console.WriteLine("生產線上有 5 個物件");
                    }
                    else
                    {
                        Console.WriteLine("從左邊加入：");
                        Console.WriteLine("左邊作業員編號：" + LeftId);
                        Console.WriteLine("右邊作業員編號：" + RightId);
                        Console.WriteLine("加入物件：" + num);
                        Console.WriteLine("生產線上有 " + length + " 物件 \n");
                    }
                }
                if (state == 2)
                {
                    if (array[LeftId] != 0)
                    {
                        int id = array[LeftId];
                        array[LeftId] = 0;
                        LeftId--;
                        if (LeftId < 0)
                        {
                            LeftId = 4;
                        }
                        int length = 0;
                        for(int i = 0;i < 5; i++)
                        {
                            if (array[i] != 0)
                            {
                                length++;
                            }
                        }

                        Console.WriteLine("從左邊刪除：");
                        Console.WriteLine("左邊作業員編號：" + LeftId);
                        Console.WriteLine("右邊作業員編號：" + RightId + "\n");
                        Console.WriteLine("刪除物件編號：" + id);
                        Console.WriteLine("生產線上有 " + length + " 物件 \n");
                    }
                    else
                    {
                        Console.WriteLine("生產線空的!");
                        Console.WriteLine("生產線上有 0 物件");
                    }
                }
                if (state == 3)
                {
                    Console.Write("請輸入物件編號：");
                    string input = Console.ReadLine();
                    num = Convert.ToInt32(input);
                    bool s = true;
                    int length = 1;
                    for (int i = 0; i < 5; i++)
                    {
                        if (array[i] != 0)
                        {
                            length++;
                        }
                    }
                    for (int i = 4; i >= 0; i--)
                    {
                        if (array[i] == 0)
                        {
                            array[i] = num;
                            RightId--;
                            if (RightId < 0)
                            {
                                RightId = 4;
                            }
                            s = false;
                            break;
                        }
                    }
                    if (s)
                    {
                        Console.WriteLine("生產線滿了");
                        Console.WriteLine("生產線上有 5 個物件");
                    }
                    else
                    {
                        Console.WriteLine("從左邊加入：");
                        Console.WriteLine("左邊作業員編號：" + LeftId);
                        Console.WriteLine("右邊作業員編號：" + RightId);
                        Console.WriteLine("加入物件：" + num);
                        Console.WriteLine("生產線上有 " + length + " 物件 \n");
                    }
                }
                if (state == 4)
                {
                    if (array[RightId] != 0)
                    {
                        int id = array[RightId];
                        array[RightId] = 0;
                        RightId++;
                        if (RightId > 4)
                        {
                            RightId = 0;
                        }
                        int length = 0;
                        for (int i = 0; i < 5; i++)
                        {
                            if (array[i] != 0)
                            {
                                length++;
                            }
                        }

                        Console.WriteLine("從右邊刪除：");
                        Console.WriteLine("左邊作業員編號：" + LeftId);
                        Console.WriteLine("右邊作業員編號：" + RightId + "\n");
                        Console.WriteLine("刪除物件編號：" + id);
                        Console.WriteLine("生產線上有 " + length +  " 物件 \n");
                    }
                    else
                    {
                        Console.WriteLine("生產線空的!");
                        Console.WriteLine("生產線上有 0 物件");
                    }
                }
                if (state == 5)
                {
                    Console.WriteLine("生產排程結束");
                    break;
                }
            }
            Console.Read();
        }
        static void start () {
            Console.WriteLine("南港公司生產排程系統");
            Console.WriteLine("請選擇：");
            Console.WriteLine("     1.從生產線左邊加入物件");
            Console.WriteLine("     2.從生產線左邊刪除物件");
            Console.WriteLine("     3.從生產線右邊加入物件");
            Console.WriteLine("     4.從生產線右邊刪除物件");
            Console.WriteLine("     5.生產排程結束");
            Console.Write("？");
            string input = Console.ReadLine();
            state = Convert.ToInt32 (input);
            if (!(state > 0 && state <= 5))
            {
                Console.WriteLine("輸入錯誤！請重新輸入!\n");
                start();
            }
        }
    }
}
