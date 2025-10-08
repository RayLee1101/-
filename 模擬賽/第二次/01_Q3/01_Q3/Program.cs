using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace _01_Q3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.Write("請輸入S=");
                string s = Console.ReadLine();
                Console.Write("請輸入X=");
                int x = Convert.ToInt32(Console.ReadLine());
                List<string> p = new List<string>();
                for (int i = 0; i < s.Length; i++)
                    p.Add("1");
                List<string> s2 = new List<string>();
                for (int i = 0; i < s.Length; i++)
                    s2.Add("0");
                //for(int i = 0; i < s.Length; i++)
                //{
                //    if (s[i] == '1')
                //    {
                //        if (i >= x)
                //            p[i - x] = "1";
                //        if (i + x < p.Count)
                //            p[i + x] = "1";
                //    }
                //}
                for (int i = 0; i < s.Length; i++)
                {
                    if (s[i] == '0')
                    {   
                        if (i >= x)
                            p[i - x] = "0";
                        if (i + x < p.Count)
                            p[i + x] = "0";
                    }
                }
                for (int i = 0; i < p.Count; i++)
                {
                    if (p[i] == "1")
                    {
                        if (i >= x)
                            s2[i - x] = "1";
                        if (i + x < s2.Count)
                            s2[i + x] = "1";
                    }
                }
                if (s == string.Join("", s2))
                    Console.WriteLine("P=" + string.Join("", p));
                else
                    Console.WriteLine("P=-1");
            }
        }
    }
}
