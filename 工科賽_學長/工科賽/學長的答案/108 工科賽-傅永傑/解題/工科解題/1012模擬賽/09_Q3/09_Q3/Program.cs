using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Diagnostics;

namespace _09_Q3
{
    class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("in1.txt", Encoding.Default);
            string data = sr.ReadToEnd();
            StreamWriter sw = new StreamWriter("out.txt");
            sw.WriteLine(PrintAns(data));
            sw.WriteLine();
            sr = new StreamReader("in2.txt", Encoding.Default);
            string data2 = sr.ReadToEnd();
            sw.WriteLine(PrintAns(data2));
            sw.Close();
        }
        static string PrintAns(string data)
        {
            Dictionary<string, int> ans = new Dictionary<string, int>();
            string aword = "";
            for (int i = 0; i < data.Length; i++)
            {
                string word = data[i].ToString().ToLower();
                if (word != " " && word != "\n" && word != "" && word != "\r")
                    aword += word;
                else
                {
                    if (aword != "" && aword != "eof")
                    {
                        if (ans.ContainsKey(aword))
                            ans[aword] += 1;
                        else
                            ans.Add(aword, 1);

                    }
                    aword = "";
                }
            }
            if (aword != "" && aword != "eof")
            {
                if (ans.ContainsKey(aword))
                    ans[aword] += 1;
                else
                    ans.Add(aword, 1);
            }
            List<int> a = ans.OrderByDescending(x => x.Value).Select(x => x.Value).ToList();
            
            return String.Join(",", a.Take(3));
        }
    }
}
