
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int m = 0; m < number; m++)
            {
                int[] input = Console.ReadLine().Split(',').Select(c => int.Parse(c)).ToArray();
                
                List<List<int>> list1 = new List<List<int>>();
                for(int i = 0; i < input[0]; i++)
                    list1.Add(Console.ReadLine().Split(' ').Select(c => int.Parse(c)).ToList());
                
                List<List<int>> list2 = new List<List<int>>();
                for (int i = 0; i < input[2]; i++)
                    list2.Add(Console.ReadLine().Split(' ').Select(c => int.Parse(c)).ToList());

                List<List<int>> list3 = new List<List<int>>();
                for (int i = 0; i < input[0]; i++)
                    list3.Add(Console.ReadLine().Split(' ').Select(c => int.Parse(c)).ToList());
                int x = 0, y = 0;
                bool search = false;
                for(int i = 0; i < list1.Count; i++)
                    for(int j  = 0; j < list1[i].Count; j++)
                        if (list1[i][j] == 9999)
                        {
                            x = j; y = i;
                            search = true;
                        }
               int ans = list3[y][0];
                if (search)
                {
                    
                    for(int i = 0;i < list1[0].Count; i++)
                    {
                        if(x != i)
                            ans -= list1[y][i] * list2[i][y];
                        
                    }
                    if (ans != 0)
                        ans /= list2[x][0];
                }
                else
                {
                    for (int i = 0; i < list2.Count; i++)
                    {
                        for (int j = 0; j < list2[i].Count; j++)
                        {
                            if (list2[i][j] == 9999)
                            {
                                x = j; y = i;
                                search = true;
                            }
                        }        
                    }
                    ans = list3[0][x];
                    for (int i = 0; i < list2.Count; i++)
                    {
                        if (y != i)
                            ans -= list1[y][i] * list2[i][y];

                    }
                    if (ans != 0)
                        ans /= list1[0][x];
                }
                result.Add(ans);
            }
            foreach (int i in result) Console.WriteLine(i);
            Console.ReadKey();
        }
    }
}
