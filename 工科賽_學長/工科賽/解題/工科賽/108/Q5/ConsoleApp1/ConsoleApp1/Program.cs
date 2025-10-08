using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("請輸入大地游戲關卡文字檔檔名: ");
                var fileName = Console.ReadLine();
                Console.WriteLine($"你輸入的檔名為 '{fileName}'");
                Console.WriteLine("大地游戲關卡文字檔内容為: ");
                var streamReader = new StreamReader("./" + fileName);
                var fileContent = streamReader.ReadToEnd();
                Console.WriteLine(fileContent);

                var splitData = fileContent.Split('\n').ToList();
                var count = Convert.ToInt32(splitData[0]);
                for (int i = 1; i <= count; i++)
                {
                    var dataList = splitData[i].TrimEnd('\r').Split(' ').ToList();
                    for (int j = 1; j <= dataList.Count(); j++)
                    {
                        var value = dataList[j - 1].toDouble();
                        if (value != 0.0)
                        {
                            data.Add(new Question
                            {
                                from = i,
                                to = j,
                                value = value
                            });
                        }
                    }
                }

                var from = splitData.Last().Split(' ').First().toInt();
                to = splitData.Last().Split(' ').Last().toInt();
                getResult(data.Where(x => x.from == from).ToList(), new List<Question>());
                var orderList = resultRoad.OrderBy(x => x.Sum(z => z.value)).ToList();

                Console.Write($"最快的闖關路綫[{splitData.Last().Replace(" ", " -> ")}]: ");

                var roadList = new List<int>();
                orderList.First().ForEach(x =>
                {
                    roadList.Add(x.from);
                    roadList.Add(x.to);
                });

                roadList = roadList.Distinct().ToList();

                Console.Write(string.Join("->", roadList));

                Console.Write($" (路途險峻程度 {orderList.First().Sum(x=>x.value)})");

                Console.WriteLine();
                Console.WriteLine();

                resultRoad.Clear();
                data.Clear();
                to = 0;
            }
        }
        
        public static List<List<Question>> resultRoad = new List<List<Question>>();
        public static List<Question> data = new List<Question>();
        public static int to;


        static void getResult(List<Question> current, List<Question> before)
        {
            current.ForEach(x =>
            {
                var list = before.ToList();
                list.Add(x);
                if (x.to == to)
                {
                    resultRoad.Add(list);
                }
                else
                {
                    var c = data.Where(y => y.from == x.to && !before.Contains(y)).ToList();
                    getResult(c, list);
                }
            });
        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }

        public static double toDouble(this string str)
        {
            return Convert.ToDouble(str);
        }
    }

    class Question
    {
        public int from;
        public int to;
        public double value;
    }
}
