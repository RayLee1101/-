using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 李承叡_Q2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<List<string>> code = new List<List<string>>();
            int n = 1;
            while (true)
            {
                Console.WriteLine("請輸入指令：");
                string input_str = Console.ReadLine();
                if (input_str == "LIST")
                {
                    foreach (List<string> str in code)
                    {
                        Console.WriteLine(str[0] + " " + str[1]);
                    }
                    Console.WriteLine("");
                }
                else
                {
                    string[] input = input_str.Split(' ');
                    for(int i = 2; i< input.Length; i++)
                    {
                        input[1] += " "  + input[i];
                    }
                    if (input[0] == "ADD")
                    {
                        List<string> list = new List<string>();
                        list.Add(n.ToString());
                        list.Add(input[1]);
                        code.Add(list);
                        Console.WriteLine("新增成功\n");
                        n++;
                    }
                    if (input[0] == "MOVE")
                    {
                        if (Convert.ToInt32(input[2]) >= code.Count) input[2] = (code.Count - 1).ToString();
                        List<List<string>> list = new List<List<string>>();
                        List<string> data = new List<string>();
                        bool id = false;
                        for(int i = 0; i < code.Count; i++)
                        {
                            if (Convert.ToInt32(code[i][0]) == Convert.ToInt32(input[1]))
                            {
                                if (Convert.ToInt32(input[2]) == i)
                                    list.Add(code[i]);
                                data = code[i];
                                id = true;   
                            }
                            else
                            {
                                if (Convert.ToInt32(input[2]) == i)
                                {
                                    if(id == true)
                                    {
                                        list.Add(code[i]);
                                        list.Add(new List<string>());
                                    }
                                    else
                                    {
                                        list.Add(new List<string>());
                                        list.Add(code[i]);
                                    }
                                }
                                else
                                {
                                    list.Add(code[i]);
                                }
                            }
                        }
                        if(id == true)
                        {
                            list[Convert.ToInt32(input[2])] = data;
                            code = list;
                            Console.WriteLine("移動成功\n");
                        }
                        else
                        {
                            Console.WriteLine("找不到對應的任務\n");
                        }
                    }
                    if (input[0] == "COMPLETE")
                    {
                        string result = "找不到對應的任務";
                        for(int i = 0; i < code.Count; i++)
                        {
                            if (code[i][0] == input[1])
                            {
                                result = code[i][1] + "完成";
                                code.Remove(code[i]);
                            }
                        }
                        Console.WriteLine(result + "\n");
                    }
                    if (input[0] == "EXIT")
                    {
                        break;
                    }
                }
            }
        }
    }
}
