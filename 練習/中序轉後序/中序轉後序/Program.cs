using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 中序轉後序
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入中序表達 ：");
            string[] innput = Console.ReadLine().Split(' ');
            Stack<string> stack = new Stack<string>();
            List<string> output = new List<string>();
            List<List<string>> list = new List<List<string>>()
            {
                new List<string>{ "+", "-" },
                new List<string>{ "*", "/" },
                new List<string>{ "(" },
            };

            foreach(string str  in innput)
            {
                int number = 0;
                if(int.TryParse(str, out number))
                    output.Add(str);
                else if (str == ")")
                {
                    string s = "";
                    do
                    {
                        s = stack.Pop();
                        if(s != "(")
                            output.Add(s);
                    } while (s != "(");
                }
                else
                {
                    int num1 = 0, num2 = 0;
                    for(int i = 0; i < 3; i++)
                        if (list[i].Contains(str))
                            num1 = i;
                    while(stack.Count > 0)
                    {
                        string str2 = stack.Pop();
                        for (int i = 0; i < 3; i++)
                            if (list[i].Contains(str2))
                                num2 = i;
                        if (num1 >= num2 || str2 == "(")
                        {
                            stack.Push(str2);
                            break;
                        }
                        else
                            output.Add(str2);
                    }
                    stack.Push(str);
                }
            }
            while(stack.Count > 0)
                output.Add(stack.Pop());
            Console.WriteLine("後續表達式為：" + string.Join("", output));
            //string input = Console.ReadLine().Replace(" ","");
            //List<char> stack = new List<char>();
            //string output = "";
            //List<List<char>> list = new List<List<char>>()
            //{
            //    new List<char>{ '(' },
            //    new List<char>{ '+', '-' },
            //    new List<char>{ '*', '/' },
            //};
            //foreach (char c in input)
            //{
            //    int number = 0;
            //    if(int.TryParse(Convert.ToString(c),out number))
            //        output += c;
            //    else if (c == ')')
            //    {
            //        for(int i = stack.Count - 1; i  >= 0; i--)
            //        {
            //            if (stack[i] != '(')
            //            {
            //                output += stack[i];
            //                stack.RemoveAt(i);
            //            }
            //            else
            //            {
            //                stack.RemoveAt(i);
            //                break;
            //            }
            //        }
            //    }
            //    else {
            //        int num1 = 0;
            //        for(int i = 0; i < 3; i++)
            //            if (list[i].IndexOf(c) != -1) num1 = i;
            //        for(int i = stack.Count - 1; i >= 0; i--)
            //        {
            //            int num2 = 0;
            //            for (int j = 0; j < 3; j++)
            //                if (list[j].IndexOf(stack[i]) != -1) num2 = j;
            //            if(num2  >= num1)
            //            {
            //                output += stack[i];
            //                stack.RemoveAt(i);
            //            }        
            //        }
            //        stack.Add(c);
            //    }
            //}
            //for(int i = stack.Count - 1; i >= 0; i--)
            //    output+= stack[i];
            //Console.WriteLine("後序排列：" + output);
            Console.ReadKey();
        }
    }
}
