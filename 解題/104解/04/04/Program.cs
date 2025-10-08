using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Permissions;
using System.Diagnostics.Eventing.Reader;

namespace _04
{
    internal class Program
    {
        public List<double> Upper = new List<double>();
        public List<double> Midden = new List<double>();
        public List<double> Lower = new List<double>();
        public List<double> Data = new List<double>();
        public List<double> Result = new List<double>();
        static void Main(string[] args)
        {
            Program myProgram = new Program();
            while(true)
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("         <1>輸入模型資料：");
                Console.WriteLine("         <2>計算平均相似度：");
                Console.WriteLine("         <3>顯示各資料相似度");
                Console.Write("請選擇：");
                string mode = Console.ReadLine();
                switch (mode)
                {
                    case "1":
                        myProgram.mode1();
                        break;
                    case "2":
                        myProgram.mode2();
                        break;
                    case "3":
                        myProgram.mode3();
                        break;
                }
                Console.Write("\n繼續：請按1，結束：請按0：");
                if(Console.ReadLine() == "0")
                    break;
            }
        }
        public void mode1()
        {
            Upper.Clear();
            Midden.Clear();
            Lower.Clear();
            Console.Write("\n輸入模型資料，總比數為：");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.Write("\n    序列< x軸>：");
            for(int i = 0; i < num; i++)
                Console.Write(i.ToString().PadLeft(2).PadRight(3));
            Console.Write("\n數據串列<上限>：");
            foreach (string str in Console.ReadLine().Split(' '))
                Upper.Add(Convert.ToInt32(str));
            Console.Write("數據串列<中心>：");
            foreach (string str in Console.ReadLine().Split(' '))
                Midden.Add(Convert.ToInt32(str));
            Console.Write("數據串列<下限>：");
            foreach (string str in Console.ReadLine().Split(' '))
                Lower.Add(Convert.ToInt32(str));
        }
        public void mode2()
        {
            Data.Clear();
            Result.Clear();
            Console.Write("請輸入「資料串列」檔名：");
            string name = Console.ReadLine();
            try
            {
                StreamReader sr = new StreamReader(name);
                string line = "";
                do
                {
                    line = sr.ReadLine();
                    if(line!=null)
                        Data.Add(Convert.ToDouble(line));
                } while (line != null);
                Console.WriteLine("已開啟「資料串列」檔名：" + name);
                for(int i = 0; i < Upper.Count; i++)
                {
                    if (Data[i] < Upper[i] && Data[i] > Lower[i])
                    {
                        double n = 1;
                        if (Data[i] > Midden[i])
                            n = 1 - (Data[i] - Midden[i]) / (Upper[i] - Midden[i]);
                        else if (Data[i] < Midden[i])
                            n = (Data[i] - Lower[i]) / (Midden[i] - Lower[i]);
                        Result.Add(n);
                    }
                    else
                        Result.Add(0);
                }
                Console.WriteLine("\n平均相似度為：" + Math.Ceiling((Result.Sum()/Result.Count()) * 1000000) / 1000000);
            }
            catch (Exception e)
            {
                Console.WriteLine("\n" + e.Message);
            }
        }
        public void mode3()
        {
            Console.Write("\n各資料相似度：");
            foreach (double d in Result)
                Console.Write(d.ToString("0.00000").PadLeft(2).PadRight(3));
            Console.Write("\n");
        }
    }
}
