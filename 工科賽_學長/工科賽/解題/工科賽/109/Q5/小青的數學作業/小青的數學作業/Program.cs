using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MSScriptControl;

namespace 小青的數學作業
{
    class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.WriteLine("請輸入運算式：  (輸入 @ 結束)");
                var input = Console.ReadLine();
                if(input == "@")
                {
                    break;
                }
                Console.WriteLine();

                Console.WriteLine("你輸入的數學運算式為：");
                Console.WriteLine(input);

                var scriptControl = new ScriptControl();
                scriptControl.Language = "VBScript";
                var result = Convert.ToUInt64(scriptControl.Eval(input)).ToString();
                var num = result.Length > 4 ? Convert.ToInt32(result.Substring(result.Length - 4, 4)) : Convert.ToInt32(result);

                Console.WriteLine("運算結果 = " + num);
                Console.WriteLine();
            }
        }
    }
}
