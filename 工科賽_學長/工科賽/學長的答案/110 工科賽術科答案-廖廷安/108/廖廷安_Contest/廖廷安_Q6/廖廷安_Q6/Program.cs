using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 廖廷安_Q6
{
    class Program
    {
        public static List<Stick> Sticks;
        public static List<Pa> Pas;

        static void Main(string[] args)
        {
            Sticks = new List<Stick>();
            Pas = new List<Pa>();
            Console.WriteLine("鍵入「輸入小圓盤」的數目及其名稱");
            string input = Console.ReadLine();
            var inputArr = input.Split(' ');
            int count = Convert.ToInt32(inputArr[0]);
            for (int i = 0; i < count; i++)
            {
                Pas.Add(new Pa()
                {
                    Type = "input",
                    Name = inputArr[i + 1],
                    Status = 0
                });
            }

            Console.WriteLine("鍵入「內部小圓盤」的數目及其名稱");
            input = Console.ReadLine();
            inputArr = input.Split(' ');
            count = Convert.ToInt32(inputArr[0]);
            for (int i = 0; i < count; i++)
            {
                Pas.Add(new Pa()
                {
                    Type = "inside",
                    Name = inputArr[i + 1],
                    Status = 0
                });
            }

            Console.WriteLine("鍵入「輸出小圓盤」的數目及其名稱");
            input = Console.ReadLine();
            inputArr = input.Split(' ');
            count = Convert.ToInt32(inputArr[0]);
            for (int i = 0; i < count; i++)
            {
                Pas.Add(new Pa()
                {
                    Type = "output",
                    Name = inputArr[i + 1],
                    Status = 0
                });
            }

            string con = "1";
            Console.WriteLine("鍵入「2-1轉移棒」的名稱及小圓盤名稱:");
            while (con == "1")
            {
                input = Console.ReadLine();
                inputArr = input.Split(' ');
                Stick stick = new Stick()
                {
                    Name = inputArr[0],
                    Parents = new List<Pa>(),
                    Childrens = new List<Pa>()
                };

                for (int i = 1; i < inputArr.Length; i++)
                {
                    if (i == inputArr.Length - 1)
                    {
                        stick.Childrens.Add(Pas.Single(x => x.Name == inputArr[i]));
                    }
                    else
                    {
                        stick.Parents.Add(Pas.Single(x => x.Name == inputArr[i]));
                    }
                }
                Sticks.Add(stick);
                Console.Write("Continue?(1/0):");
                con = Console.ReadLine();
            }

            con = "1";
            Console.WriteLine("鍵入「1-1轉移棒」的名稱及小圓盤名稱:");
            while (con == "1")
            {
                input = Console.ReadLine();
                inputArr = input.Split(' ');
                Stick stick = new Stick()
                {
                    Name = inputArr[0],
                    Parents = new List<Pa>(),
                    Childrens = new List<Pa>()
                };

                for (int i = 1; i < inputArr.Length; i++)
                {
                    if (i == inputArr.Length - 1)
                    {
                        stick.Childrens.Add(Pas.Single(x => x.Name == inputArr[i]));
                    }
                    else
                    {
                        stick.Parents.Add(Pas.Single(x => x.Name == inputArr[i]));
                    }
                }
                Sticks.Add(stick);
                Console.Write("Continue?(1/0):");
                con = Console.ReadLine();
            }

            string output = Sticks.Aggregate("", (x, y) =>
            {
                string parents = y.Parents.Aggregate("", (a, b) =>
                {
                    return a + " " + b.Name;
                });
                string childrens = y.Childrens.Aggregate("", (a, b) =>
                {
                    return a + " " + b.Name;
                });
                return x + " " + y.Name + ": " + parents.Trim() + " " + childrens.Trim();
            });
            Console.WriteLine("轉移棒與小圓盤的關係:" + output.Trim());

            output = Pas.Aggregate("", (x, y) =>
            {
                var sticks = Sticks.Where(a => a.Childrens.Any(b => b.Name == y.Name) || a.Parents.Any(b => b.Name == y.Name)).OrderBy(a => a.Name).ToList();
                string stickName = sticks.Aggregate("", (a, b) =>
                {
                    return a + b.Name + " ";
                });
                return x + " " + y.Name + ":" + stickName.Trim();
            });
            Console.WriteLine("小圓盤與轉移棒的關係:");
            Console.WriteLine(output);

            con = "1";
            while(con == "1")
            {
                Console.Write("鍵入將放權杖的小圓盤名稱:");
                string paName = Console.ReadLine();
                Pas.Single(x => x.Name == paName).Status = 1;
                output = Pas.Aggregate("", (x, y) =>
                {
                    return x + y.Name + ":" + y.Status.ToString() + " ";
                });
                Console.WriteLine("查看各個小圓盤權杖的情況:" + output);
                Console.WriteLine("執行轉移棒");
                Sticks.ForEach(x =>
                {
                    if (x.Parents.All(y => y.Status == 1))
                    {
                        x.Parents.ForEach(y =>
                        {
                            y.Status = 0;
                        });
                        x.Childrens.ForEach(y =>
                        {
                            y.Status = 1;
                        });
                    }
                });
                output = Pas.Aggregate("", (x, y) =>
                {
                    return x + y.Name + ":" + y.Status.ToString() + " ";
                });
                Console.WriteLine("查看各個小圓盤權杖的情況:" + output);
                Console.Write("Continue?(1/0)");
                con = Console.ReadLine();
            }
        }
    }

    class Stick
    {
        public string Name;
        public List<Pa> Parents;
        public List<Pa> Childrens;
    }

    class Pa
    {
        public string Type;
        public string Name;
        public int Status;
    }
}
