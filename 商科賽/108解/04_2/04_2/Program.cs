using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace _04_2
{
    internal class Program
    {
        //public class C : Comparer<Queue_item>
        //{
        //    public override int Compare(Queue_item x, Queue_item y)
        //    {
        //        return x.val - y.val;
        //    }
        //}
        List<Queue_item> queue = new List<Queue_item>();
        static void Main(string[] args)
        {
            Program program = new Program();
            int number = Convert.ToInt32(Console.ReadLine());
            List<int> result = new List<int>();
            for(int i = 0; i < number; i++)
            {
                program.queue = new List<Queue_item>();
                List<List<int>> data = new List<List<int>>();
                int height = Convert.ToInt32(Console.ReadLine());
                int width = Convert.ToInt32(Console.ReadLine());
                for(int j = 0; j < height; j++)
                {
                    List<int> d = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToList();
                    data.Add(d);
                }
                Queue_item item = new Queue_item(data[0][0],0,0);
                program.queue.Add(item);
                int num = 0;
                while(program.queue.Count() > 0)
                {
                    item = program.queue[0];
                    program.queue.RemoveAt(0);
                    if (item.i == data.Count - 1 && item.j == data[item.i].Count - 1)
                    {
                        num = item.val;
                        break;
                    }
                    if (item.i < data.Count() - 1)
                    {
                        program.sort(new Queue_item((item.val + data[item.i + 1][item.j]), item.i + 1, item.j));
                    }
                    if (item.j < data[item.i].Count - 1)
                    {
                        program.sort(new Queue_item((item.val + data[item.i][item.j + 1]), item.i, item.j + 1));
                    }
                    //queue.Sort(new C());
                }
                result.Add(num);
            }
            foreach (int i in result)
                Console.WriteLine(i.ToString());
            Console.ReadKey();
        }
        public void sort(Queue_item item)
        {
            int up = 0, down = queue.Count();
            if (queue.Count() == 0)
            {
                queue.Add(item);
            }
            while (!(up + 1 == down))
            {
                int mid = (up + down) / 2;
                if (item.val > queue[mid].val)
                    up = mid;
                else if (item.val < queue[mid].val)
                    down = mid;
            }
            queue.Insert(up + 1, item);
        }
        //public int search()
        //{
        //    Queue_item item = queue.Dequeue();
        //    if (item.i < data.Count() - 1)
        //    {
        //        queue.Enqueue(new Queue_item((item.val + data[item.i + 1][item.j]), item.i + 1,item.j ));
        //    }
        //    if (item.j < data[item.i].Count - 1)
        //    {
        //        queue.Enqueue(new Queue_item((item.val + data[item.i][item.j + 1]), item.i, item.j + 1));
        //    }
        //    if (item.i == data.Count - 1 && item.j == data[item.i].Count - 1)
        //        return item.val;
        //    else
        //        search();
        //}
    }
}
