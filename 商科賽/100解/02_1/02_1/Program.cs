using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<List<int>> map = new List<List<int>>();
            for(int i = 0; i < 15; i++)
            {
                string input = Console.ReadLine();
                List<int> list = new List<int>();
                foreach(char c in input)
                {
                    list.Add(Convert.ToInt32(Convert.ToString(c)));
                }
                map.Add(list);
            }
            Console.ReadLine();
            List<List<int>> map2 = new List<List<int>>();
            for (int i = 0; i < 15; i++)
            {
                string input = Console.ReadLine();
                List<int> list = new List<int>();
                foreach (char c in input)
                {
                    list.Add(Convert.ToInt32(Convert.ToString(c)));
                }
                map2.Add(list);
            }
            int num1 = search(map);
            Console.WriteLine((num1 <= number) ? "TRUE": "FALSE");
            int num2 = search(map2);
            Console.WriteLine((num2 <= number) ? "TRUE": "FALSE");
            Console.ReadKey();
        }
        static public int search(List<List<int>> map)
        {
            Queue<List<int>> queue = new Queue<List<int>>();
            List<List<bool>> state = new List<List<bool>>();
            for(int i = 0; i < 15; i++)
            {
                List<bool> list = new List<bool>();
                for (int j = 0; j < 15; j++)
                    list.Add(false);
                state.Add(list);
            }
            queue.Enqueue(new List<int> { 0, 0, 0});//y x n
            state[0][0] = true;
            int ans = 1000000000;
            while (queue.Count > 0)
            {
                List<int> list = queue.Dequeue();
                if (list[0] == 14 && list[1] == 14)
                {
                    ans = list[2] - 1;
                    break;
                }
                if (list[1] > 0 && map[list[0]][list[1] - 1] == 0 && !state[list[0]][list[1] - 1])
                {
                    queue.Enqueue(new List<int> { list[0], list[1] - 1, list[2] + 1 });
                    state[list[0]][list[1] - 1] = true;
                }
                if (list[0] > 0 && map[list[0] - 1][list[1]] == 0 && !state[list[0] - 1][list[1]])
                {
                    queue.Enqueue(new List<int> { list[0] - 1, list[1], list[2] + 1 });
                    state[list[0] - 1][list[1]] = true;
                }
                if (list[1] < 14 && map[list[0]][list[1] + 1] == 0 && !state[list[0]][list[1] + 1])
                {
                    queue.Enqueue(new List<int> { list[0], list[1] + 1, list[2] + 1 });
                    state[list[0]][list[1] + 1] = true;
                }
                if (list[0] < 14 && map[list[0] + 1][list[1]] == 0 && !state[list[0] + 1][list[1]])
                {
                    queue.Enqueue(new List<int> { list[0] + 1, list[1], list[2] + 1 });
                    state[list[0] + 1][list[1]] = true;
                }
            }
            return ans;
        }
    }
}
