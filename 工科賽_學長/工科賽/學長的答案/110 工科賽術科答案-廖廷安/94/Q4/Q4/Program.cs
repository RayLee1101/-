using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MSScriptControl;

namespace Q4
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                List<string> lines = new List<string>();
                for (int i = 0; i < 4; i++)
                {
                    lines.Add(Console.ReadLine());
                }

                lines.ForEach(x =>
                {
                    Console.WriteLine(Calc(x));
                });
            }
        }

        static double Calc(string line)
        {
            ScriptControl scriptControl = new ScriptControlClass()
            {
                Language = "javascript"
            };
            var split = line.Split(' ').Select(x => Convert.ToDouble(scriptControl.Eval(x))).ToList();
            return Math.Round(split[0] * split[1] / split[2]);
        }
    }
}
