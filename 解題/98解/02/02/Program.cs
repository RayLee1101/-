using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("輸入 N = ");
            int n = Convert.ToInt32(Console.ReadLine());
            List<string> data = new List<string>();
            if(n > 0) 
                data.Add("1");
            for (int i = 1; i < n; i++)
            {
                string str = "";
                int num = 0;
                char last = '0';
                foreach(char c in data[i - 1])
                {
                    if(last == '0')
                        last = c;
                    if(c != last)
                    {
                        str += num.ToString() + last.ToString();
                        last = c;
                        num = 0;
                    }
                    num++;
                }
                str += num.ToString() + last.ToString();
                data.Add(str);
            }
            foreach (string str in data) Console.WriteLine(str);
            Console.ReadLine();
        }
    }
}
