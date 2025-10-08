using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<List<int>> map = new List<List<int>>();
            for (int i = 0; i < 15; i++)
            {
                string input = Console.ReadLine();
                List<int> list = new List<int>();
                foreach (char c in input)
                {
                    list.Add(Convert.ToInt32(Convert.ToString(c)));
                }
                map.Add(list);
            }
            Console.ReadLine();
            int[] start1 = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
            int[] end1 = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
            int num1 = search(map, start1[0] - 1, start1[1] - 1, end1[0] - 1, end1[1] - 1);
            Console.ReadLine();
            int[] start2 = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
            int[] end2 = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
            int num2 = search(map, start2[0] - 1, start2[1] - 1, end2[0] - 1, end2[1] - 1);
            Console.WriteLine((num1 <= number)?"TRUE":"FALSE");
            Console.WriteLine((num2 <= number)?"TRUE":"FALSE");
            Console.ReadKey();
        }
        static public int search(List<List<int>> map, int y , int x, int end_y, int end_x)
        {
            Queue<List<int>> queue = new Queue<List<int>>();
            List<List<bool>> state = new List<List<bool>>();
            for (int i = 0; i < 15; i++)
            {
                List<bool> list = new List<bool>();
                for (int j = 0; j < 15; j++)
                    list.Add(false);
                state.Add(list);
            }
            
            queue.Enqueue(new List<int> { y, x, 0 });//y x n
            state[y][x] = true;
            int ans = 1000000000;
            while (queue.Count > 0)
            {
                List<int> list = queue.Dequeue();
                if (list[0] == end_y && list[1] == end_x)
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
