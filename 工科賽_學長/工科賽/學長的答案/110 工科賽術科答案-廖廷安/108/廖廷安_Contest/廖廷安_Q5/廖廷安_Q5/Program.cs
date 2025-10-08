using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace 廖廷安_Q5
{
    class Program
    {
        public static List<Cross> Crosses;
        public static List<ResultCross> ResultCrosses;
        public static int CrossesNum;
        public static int Start, End;
        static void Main(string[] args)
        {
            Crosses = new List<Cross>();
            ResultCrosses = new List<ResultCross>();
            Console.Write("請輸入大地遊戲關卡文字檔檔名: ");
            string fileName = Console.ReadLine();
            Console.WriteLine($"你輸入檔名為 '{fileName}'");
            StreamReader reader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + fileName);
            string line = "";
            int lineIndex = 0;
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                Console.WriteLine(line);
                if (lineIndex == 0)
                {
                    CrossesNum = Convert.ToInt32(line);
                }
                else if (lineIndex <= CrossesNum)
                {
                    var array = line.Split(' ').ToList();
                    int i = 0;
                    array.ForEach(x =>
                    {
                        if (x != "0.0")
                        {
                            Crosses.Add(new Cross()
                            {
                                Start = lineIndex,
                                End = i + 1,
                                Hard = Convert.ToDouble(x)
                            });
                        }
                        i += 1;
                    });
                }
                else
                {
                    var arr = line.Split(' ');
                    Start = Convert.ToInt32(arr[0]);
                    End = Convert.ToInt32(arr[1]);
                }
                lineIndex += 1;
            }
            var curr = Crosses.Where(x => x.Start == Start).ToList();
            getResult(curr, new List<Cross>());
            var result = ResultCrosses.OrderBy(x => x.TotalHard).FirstOrDefault();
            if (result != null)
            {
                var output = result.Crosses.Aggregate("", (a, b) => a + b.Start + "->");
                output += result.Crosses.Last().End;
                Console.WriteLine($"最快闖關路線 [{Start} -> {End}]: {output} (路途險峻程度 {result.TotalHard})");
            }
            Console.ReadKey();
        }

        static void getResult(List<Cross> curr, List<Cross> crosses)
        {
            curr.ForEach(x =>
            {
                List<Cross> cs = crosses.ToList();
                cs.Add(x);
                if (x.End == End)
                {
                    ResultCrosses.Add(new ResultCross()
                    {
                        Crosses = cs,
                        TotalHard = cs.Aggregate(0d, (a, b) => a + b.Hard)
                    });
                }
                else
                {
                    var c = Crosses.Where(y => y.Start == x.End && !crosses.Contains(y)).ToList();
                    getResult(c, cs);
                }
            });
        }
    }

    class Cross
    {
        public int Start;
        public int End;
        public double Hard;
    }

    class ResultCross
    {
        public List<Cross> Crosses;
        public double TotalHard;
    }
}
