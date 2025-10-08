using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_Q6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入matrix的 n m：");
            int[] size = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
            List<List<string>> matrix = new List<List<string>>();
            for(int i = 0; i < size[0]; i++)
            {
                List<string> ints = Console.ReadLine().Split(' ').ToList();
                matrix.Add(ints);
            }
            int max = 0;
            for(int n = 1; n < Math.Min(size[0], size[1]); n++)
            {
                for(int i = 0; i <= matrix.Count - n; i++)
                {
                    for (int j = 0; j <= matrix[i].Count - n; j++)
                    {
                        bool state = true;
                        for (int k = 0; k < n; k++)
                        {
                            if (matrix[i][j + k] != "X") state = false;
                            if (matrix[i + k][j] != "X") state = false;
                            if (matrix[i + n - 1][j + k] != "X") state = false;
                            if (matrix[i + k][j + n - 1] != "X") state = false;
                        }
                        if (state)
                            max = n;
                    }
                }
            }
            Console.WriteLine("輸出：" + max);
            Console.ReadLine();
        }
    }
}
