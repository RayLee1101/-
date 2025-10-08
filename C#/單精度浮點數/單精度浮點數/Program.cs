using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 單精度浮點數
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入數字：");
            string value = Console.ReadLine();
            int n1 = (Convert.ToDouble(value) > 0) ? 0 : 1 ;
            double[] num = value.Split('.').Select(x => double.Parse(x)).ToArray();
            double[] nums = new double[2] { Convert.ToDouble(value.Split('.')[0]), Convert.ToDouble(value) % 1  };
            List<int> n2 = new List<int>();
            List<int> n3 = new List<int>();
            while (nums[0] > 0)
            {
                if (nums[0] % 2 == 1)
                {
                    nums[0] = (nums[0] - 1) / 2;
                    n2.Add(1);
                }
                else
                {
                    nums[0] = nums[0] / 2;
                    n2.Add(0);
                }
            }
            n2.Reverse();
            for(int i = 1; i <= 23; i++)
            {
                double m = nums[1] * 2;
                if(m >= 1)
                {
                    n3.Add(1);
                    nums[1] = m - 1;
                }
                else
                {
                    n3.Add(0);
                    nums[1] = m;
                }
            }
            int n = n2.Count;
            n = n3.Count;
            n = 0;
            if (Convert.ToDouble(value) > 1)
            {
                n = n2.Count - 1;
            }
            else
            {
                for (int i = 0; i < n3.Count; i++)
                {
                    if (n2[i] == 1)
                        n = -1 * (i + 1);
                }
            }
            n += 127;
            n2.Remove(n2[0]);
            var res = n2.ToList();
            int index = 0;
            while(res.Count < 23) 
            {
                res.Add(n3[index]);
                index++;
            }
            Console.WriteLine(n1 + "" + Convert.ToString(n, 2).PadLeft(8,'0') + "" + string.Join("",res).PadRight(23, '0'));
            Console.Read();
        }
    }
}
