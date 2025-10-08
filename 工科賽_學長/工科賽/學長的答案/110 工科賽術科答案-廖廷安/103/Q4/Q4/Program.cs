using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Q4
{
    class Program
    {
        static List<Student> students;
        static List<Sport> sports;

        static void Main(string[] args)
        {
            sports = new List<Sport>()
            {
                new Sport()
                {
                    Type = 1,
                    Name = "大隊接力"
                },
                new Sport()
                {
                    Type = 1,
                    Name = "一顆球的距離"
                },
                new Sport()
                {
                    Type = 1,
                    Name = "天旋地轉"
                },
                new Sport()
                {
                    Type = 1,
                    Name = "滾大球袋鼠跳"
                },
                new Sport()
                {
                    Type = 1,
                    Name = "牽手同心"
                },
                new Sport()
                {
                    Type = 2,
                    Name = "100公尺"
                },
                new Sport()
                {
                    Type = 2,
                    Name = "400公尺接力"
                },
                new Sport()
                {
                    Type = 2,
                    Name = "800公尺接力"
                },
                new Sport()
                {
                    Type = 2,
                    Name = "跳高"
                }
            };

            string con = "1";
            while (con == "1")
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("    <1>批次輸入：");
                Console.WriteLine("    <2>選手查詢");
                Console.WriteLine("    <3>刪除：");
                Console.WriteLine("    <4>逐筆輸入：");
                Console.WriteLine("    <5>顯示所有資料：");
                Console.Write("請選擇：");
                switch (Console.ReadLine())
                {
                    case "1":
                        students = new List<Student>();
                        FileStream fileStream = new FileStream(AppDomain.CurrentDomain.BaseDirectory + "\\input.txt", FileMode.Open);
                        StreamReader reader = new StreamReader(fileStream, Encoding.Default);
                        string line = reader.ReadLine();
                        while (line != null)
                        {
                            var sp = line.Split(' ').ToList();
                            var data = string.Join(" ", sp.Take(3));
                            Student student = students.SingleOrDefault(x => x.Data == data);
                            var spo = sports.Single(x => x.Name == sp[4]);
                            if (student == null)
                            {
                                student = new Student()
                                {
                                    Data = data,
                                    Sex = sp[3] == "男" ? 1 : 0,
                                    Sports = new List<Sport>()
                                };
                                students.Add(student);
                            }
                            student.Sports.Add(spo);
                            line = reader.ReadLine();
                        }
                        reader.Dispose();
                        fileStream.Close();
                        break;
                    case "2":
                        Console.WriteLine("選手查詢，");
                        Console.Write("請輸入 班級、學號、姓名：");
                        string input = Console.ReadLine().Trim();
                        Student s = students.SingleOrDefault(x => x.Data == input);
                        if (s == null)
                        {
                            Console.WriteLine("查無該學生");
                            break;
                        }
                        s.Sports.ForEach(x =>
                        {
                            Console.WriteLine(s.Data + " " + s.Sex + " " + x.Name);
                        });
                        break;
                    case "3":
                        Console.WriteLine("刪除資料，");
                        Console.Write("請輸入 班級、學號、姓名及報名項目：");
                        input = Console.ReadLine().Trim();
                        var split = input.Split(' ').ToList();
                        s = students.SingleOrDefault(x => x.Data == string.Join(" ", split.Take(3)) && x.Sports.FindIndex(y => y.Name == split.Last()) != -1);
                        if (s == null)
                        {
                            Console.WriteLine("查無該學生");
                            break;
                        }
                        Console.WriteLine("被刪除選手資料：" + s.Data + " " + (s.Sex == 1 ? "男" : "女") + " " + split.Last());
                        s.Sports.RemoveAt(s.Sports.FindIndex(x => x.Name == split.Last()));
                        break;
                    case "4":
                        Console.WriteLine("逐筆輸入，");
                        Console.Write("請輸入 班級、學號、姓名：");
                        input = Console.ReadLine().Trim();
                        s = students.SingleOrDefault(x => x.Data == string.Join(" ", input.Split(' ').Take(3)));
                        if (s == null)
                        {
                            Console.WriteLine("查無該學生");
                            break;
                        }
                        Console.WriteLine("報名項目：");
                        string abc = "abcdefghi";
                        int index = 0;
                        sports.ForEach(x =>
                        {
                            Console.WriteLine(abc.Substring(index, 1) + "：" + x.Name);
                            index += 1;
                        });
                        Console.Write("請選擇：");
                        index = abc.IndexOf(Console.ReadLine());
                        Sport sport = sports[index];
                        split = s.Data.Split(' ').ToList();
                        Console.WriteLine($"輸入班級：{split[0]}、學號：{split[1]}、姓名：{split[2]}、性別：{(s.Sex == 1 ? "男" : "女")}、報名項目：{sport.Name}");
                        s.Sports.ForEach(x =>
                        {
                            Console.WriteLine(s.Data + " " + s.Sex + " " + x.Name);
                        });
                        var sps = s.Sports.Where(x => x.Name != "大隊接力").ToList();
                        if (sps.Count == 0)
                        {
                            s.Sports.Add(sport);
                            continue;
                        } else if (!sps.Any(x => x.Type == sport.Type))
                        {
                            if (sps.First().Type == 1)
                            {
                                Console.WriteLine("已報名團體賽，不能再報名個人賽");
                                continue;
                            } else
                            {
                                Console.WriteLine("已報名個人賽，不能再報名團體賽");
                                continue;
                            }
                        } else if (sps.Count(x => x.Type == sport.Type) > 1)
                        {
                            if (sps.First().Type == 1)
                            {
                                Console.WriteLine("已報團體賽，不能再報名超過2項");
                                continue;
                            }
                            else
                            {
                                Console.WriteLine("已報個人賽，不能再報名超過2項");
                                continue;
                            }
                        }
                        s.Sports.Add(sport);
                        break;
                    case "5":
                        students.ForEach(x =>
                        {
                            x.Sports.ForEach(y =>
                            {
                                Console.WriteLine(x.Data + " " + x.Sex + " " + y.Name);
                            });
                        });
                        break;
                }
                Console.Write("繼續：請按1，結束：請按0：");
                con = Console.ReadLine();
                Console.WriteLine();
            }
        }
    }

    class Student
    {
        public string Data { get; set; }
        public int Sex { get; set; }
        public List<Sport> Sports { get; set; }
    }

    class Sport
    {
        public int Type { get; set; }
        public string Name { get; set; }
    }
}
