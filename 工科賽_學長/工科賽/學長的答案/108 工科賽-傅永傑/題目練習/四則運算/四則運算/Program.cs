using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MSScriptControl;

namespace 四則運算
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入運算式:");
                string data = Console.ReadLine();
                ScriptControl sc = new ScriptControl();
                sc.Language = "VBScript";
                Console.WriteLine(sc.Eval(data));
            }
        }
    }
}
