using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_Q4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<List<string>> map = new List<List<string>>();
            List<List<bool>> state = new List<List<bool>>();
            Console.Write("1.請輸入島嶼陣列資訊N*N，N=");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("2.請輸入島嶼資訊");
            for(int i = 0; i < number; i++)
            {
                map.Add(Console.ReadLine().Split(' ').ToList());
                List<bool> list= new List<bool>();
                for (int j = 0; j < number; j++)
                    list.Add(false);
                state.Add(list);
            }
            int sum = 0;
            for(int i = 0; i < number; i++)
            {
                for(int j = 0; j < number; j++) 
                {
                    if (map[i][j] == "1" && !state[i][j])
                    {
                        state = fun(map, state, i , j);
                        sum++;
                    }
                }
            }
            Console.WriteLine("島嶼數量為：" + sum);
            Console.ReadKey();
        }
        static List<List<bool>> fun(List<List<string>> map, List<List<bool>> state, int i, int j)
        {
            for (int k = Math.Max(i - 1, 0); k <= Math.Min(state.Count - 1, i + 1); k++)
            {
                for (int l = Math.Max(j - 1, 0); l <= Math.Min(state.Count - 1, j + 1); l++)
                {
                    if (map[k][l] == "1" && !state[k][l])
                    {
                        state[k][l] = true;
                        state = fun(map, state, k, l);
                    }
                }
            }
            return state;
        }
    }
}
