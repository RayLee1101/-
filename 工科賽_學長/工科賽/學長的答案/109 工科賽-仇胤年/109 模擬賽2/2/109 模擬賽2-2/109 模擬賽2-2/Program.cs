using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _109_模擬賽2_2
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入火柴資料：");
                string input = Console.ReadLine();
                string[] a = input.Split(',');
                List<int> data = new List<int>();
                foreach(string b in a)
                {
                    data.Add(Convert.ToInt32(b));
                }
                bool can = false;
                int sum = data.Sum();
                if (sum % 4 == 0)
                {
                    int l = sum / 4;
                    data.Sort();
                    data.Reverse();
                    int[] u = new int[data.Count()];
                    can = true;
                    for (int i=0;i<=3;i++)
                    {
                        if (!t(data,0,0,l,u))
                        {
                            can = false;
                            break;
                        }
                    }
                }
                if (can)
                {
                    Console.WriteLine("\n邊長為"+(sum/4)+"的正方形\n");
                }
                else
                {
                    Console.WriteLine("\n不能形成正方形\n");
                }
            }
        }


        public static bool t(List<int> data,int i,int sum,int tt,int[] u)
        {
            if (tt == sum)
            {
                return true;
            }
            if(sum > tt)
            {
                return false;
            }
            for (int j=i;j<=data.Count()-1;j++)
            {
                if (u[j] == 1)
                {
                    continue;
                }
                u[j] = 1;
                if (t(data,j+1,sum+data[j],tt,u))
                {
                    return true;
                }
                u[j] = 0;
            }
            return false;
        }
    }
}
