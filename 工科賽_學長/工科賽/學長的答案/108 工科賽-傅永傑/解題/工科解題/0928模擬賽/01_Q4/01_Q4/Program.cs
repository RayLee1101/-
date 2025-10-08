using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _01_Q4
{
    class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("in1.txt");
            
            StreamWriter sw = new StreamWriter("out.txt");
            int n = Convert.ToInt32(sr.ReadLine());
            for(int i = 0;i<n;i++)
            {
                string anscode = Check(sr.ReadLine());
                sw.WriteLine(anscode);
            }
            sr.Close();
            sr = new StreamReader("in2.txt");
            n = Convert.ToInt32(sr.ReadLine());
            for (int i = 0; i < n; i++)
            {
                string anscode = Check(sr.ReadLine());
                sw.WriteLine(anscode);
            }
            sw.Close();
            sr.Close();
        }

        static public string Check(string code)
        {
            string word = "";
            for(int i = 0; i < 4;i++)
            {
                int d = 0;
                switch(code[i].ToString())
                {
                    case "A":
                    case "B":
                    case "C":
                    case "D":
                    case "E":
                    case "F":
                        d = code[i] - 55;
                        break;
                    default:
                        d = Convert.ToInt32(code[i].ToString());
                        break;
                }
                word += Convert.ToString(d, 2).PadLeft(4, '0');
            }
            string[] check = new string[22];
            int icount1 = 0;
            for(int i = 1;i <= 21;i++)
            {
                if(i != 1 && i != 2 && i != 4 && i != 8 && i != 16)
                {
                    check[i] = word[icount1].ToString();
                    icount1 += 1;
                }
            }
            string[] xcode = new string[17];
            int icount2 = 0;
            for (int i = 1; i <= 21; i++)
            {
                if(check[i] == "1")
                {
                    icount2 += 1;
                    xcode[icount2] = Convert.ToString(i, 2).PadLeft(5, '0');
                }
            }
            int[] even = new int[5];
            for(int i = 1;i <= icount2;i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if(xcode[i][j].ToString() == "1")
                    {
                        even[j] += 1;
                    }
                }
            }
            string ans = "";
            for(int i = 4;i>=0;i--)
            {
                if(even[i] % 2 == 0)
                {
                    ans += "0";
                }
                else
                {
                    ans += "1";
                }
            }
            return ans;
        }
    }
}
