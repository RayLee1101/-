using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _103_4
{
    class Program
    {
        class Student
        {
            public string Class;
            public string Number;
            public string Name;
            public string Sex;
            public List<Mission> Missions;
            public Student(string Class, string number, string name, string sex)
            {
                this.Class = Class;
                this.Number = number;
                this.Name = name;
                this.Sex = sex;
                this.Missions = new List<Mission>();
            }
        }
        class Mission
        {
            public string name;
            public int kind;
            public string number;
            public Mission(string name, int kind, string number)
            {
                this.name = name;
                this.kind = kind;
                this.number = number;
            }
        }

        static List<Student> students = new List<Student>();
        static List<Mission> missions = new List<Mission>()
        {
            new Mission("大隊接力", 3, "a"),
            new Mission("一顆球的距離", 2, "b"),
            new Mission("天旋地轉", 2, "c"),
            new Mission("滾大球袋鼠跳", 2, "d"),
            new Mission("牽手同心", 2, "e"),
            new Mission("100公尺", 1, "f"),
            new Mission("400公尺接力", 1, "g"),
            new Mission("800公尺", 1, "h"),
            new Mission("跳高", 1, "i"),
        };
        static void Main(string[] args)
        {
            while(true)
            {
                Console.WriteLine("請選擇操作項目：");
                Console.WriteLine("       <1>批次輸入：");
                Console.WriteLine("       <2>選手查詢：");
                Console.WriteLine("       <3>刪除：");
                Console.WriteLine("       <4>逐筆輸入：");
                Console.WriteLine("       <5>顯示所有資料：");
                Console.Write("請選擇：");
                switch (Console.ReadLine())
                {
                    case "1":
                        EnterData();
                        break;
                    case "2":
                        SearchStudent();
                        break;
                    case "3":
                        DeleteStudent();
                        break;
                    case "4":
                        EnterOneData();
                        break;
                    case "5":
                        ViewAllData();
                        break;
                    default:
                        Console.WriteLine("無此選項，請重新再來");
                        break;
                }
                Console.Write("繼續：請按1，結束：請按0：");
                if(Console.ReadLine() != "1")
                    break;
            }
        }
        static void EnterData()
        {
            string row = "";
            StreamReader sr = new StreamReader("input.txt", Encoding.Default);
            while((row = sr.ReadLine()) != null)
            {
                string[] data = row.Split(' ');
                int count = -1;
                Mission mission = missions.Find(x => x.name == data[4]);
                if((count = students.FindIndex(x => x.Class == data[0] && x.Number == data[1] && x.Name == data[2] && x.Sex == data[3])) != -1)
                {
                    if(CheckStudent(students[count], mission) == "")
                        students[count].Missions.Add(mission);
                }
                else
                {
                    Student student = new Student(data[0], data[1], data[2], data[3]);
                    student.Missions.Add(mission);
                    students.Add(student);
                }
            }
            sr.Close();
        }

        static void SearchStudent()
        {
            Console.WriteLine("選手查詢，");
            Console.Write("請輸入 班級、學號、姓名及性別：");
            string[] data = Console.ReadLine().Split(' ');
            Student student = students.Find(x => x.Class == data[0] && x.Number == data[1] && x.Name == data[2] && x.Sex == data[3]);
            if (student == null)
                Console.WriteLine("查無學生！");
            else
            {
                for(int i = 0;i<student.Missions.Count;i++)
                {
                    Console.WriteLine($"{student.Class} {student.Number} {student.Name} {student.Sex} {student.Missions[i].name}");
                }
            }
        }

        static void DeleteStudent()
        {
            Console.WriteLine("刪除資料，");
            Console.Write("請輸入 班級、學號、姓名及報名項目：");
            string[] data = Console.ReadLine().Split(' ');
            Student student = students.Find(x => x.Class == data[0] && x.Number == data[1] && x.Name == data[2]);
            if (student == null)
                Console.WriteLine("查無學生！");
            else
            {
                student.Missions.Remove(missions.Find(x => x.name == data[3]));
            }
            Console.WriteLine("被刪除的選手資料："+ String.Join(" ", data));
        }

        static void EnterOneData()
        {
            Console.WriteLine("逐筆輸入，");
            Console.Write("請輸入 班級、學號、姓名及性別：");
            string[] data = Console.ReadLine().Split(' ');
            Student student = students.Find(x => x.Class == data[0] && x.Number == data[1] && x.Name == data[2] && x.Sex == data[3]);
            if (student == null)
                Console.WriteLine("查無學生！");
            else
            {
                Console.WriteLine("報名項目：");
                for(int i = 0;i<missions.Count;i++)
                {
                    Console.WriteLine(missions[i].number + "：" + missions[i].name);
                }
                Console.Write("請選擇：");
                string number = Console.ReadLine();
                Mission mission = missions.Find(x => x.number == number);
                Console.WriteLine($"輸入班級：{student.Class}、學號：{student.Number}、姓名：{student.Name}、性別：{student.Sex}、報名項目：{mission.name}");
                string message = CheckStudent(student, mission);
                if (message == "")
                    student.Missions.Add(mission);
                for (int i = 0; i < student.Missions.Count; i++)
                {
                    Console.WriteLine($"{student.Class} {student.Number} {student.Name} {student.Sex} {student.Missions[i].name}");
                }
                if (message != "")
                    Console.WriteLine(message);
            }
        }

        static void ViewAllData()
        {
            students.ForEach(student =>
            {
                for(int i = 0;i<student.Missions.Count;i++)
                {
                    Console.WriteLine($"{student.Class} {student.Number} {student.Name} {student.Sex} {student.Missions[i].name}");
                }
            });
        }

        static string CheckStudent(Student student, Mission mission)
        {
            if (mission.name == "大隊接力")
                return "";
            if (student.Missions.Count(x => x.name == mission.name) != 0)
                return $"此項目已報名過";
            if (student.Missions.Count(x => x.kind == (mission.kind == 1 ? 2 : 1)) != 0)
                return $"已報{(mission.kind == 1 ? "個人" : "團體")}賽，不能再報名{(mission.kind == 2 ? "個人" : "團體")}賽！";
            return student.Missions.Count(x => x.kind == mission.kind) != 2 ? "" : $"已報{(mission.kind == 1 ? "個人" : "團體")}賽，不能再報名超過2項！"; ;
            
        }
    }
}
