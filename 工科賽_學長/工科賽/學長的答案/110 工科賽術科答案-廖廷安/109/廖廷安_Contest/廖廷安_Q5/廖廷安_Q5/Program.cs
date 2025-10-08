using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MSScriptControl; //MSScriptControl 加入方法 => 方案總管 -> 右鍵「參考」-> 加入參考 -> 左側「COM」 -> 搜尋Microsoft Script Control 1.0

namespace 廖廷安_Q5
{
    class Program
    {
        static void Main(string[] args)
        {
            MSScriptControl.ScriptControl scriptControl = new MSScriptControl.ScriptControlClass();
            scriptControl.Language = "javascript";
            Console.WriteLine("請輸入運算式:  (輸入 @ 結束)");
            string input = Console.ReadLine();
            while(input != "@")
            {
                Console.WriteLine();
                Console.WriteLine("你輸入的數學運算式為:");
                string result = scriptControl.Eval($"{input}").ToString();
                result = result.TrimStart('0');
                Console.WriteLine($"運算結果 = {result}");
                Console.WriteLine();
                Console.WriteLine("請輸入運算式:  (輸入 @ 結束)");
                input = Console.ReadLine();
            }
        }
    }
}
