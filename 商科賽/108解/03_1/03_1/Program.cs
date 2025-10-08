using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = Convert.ToInt32(Console.ReadLine());
            List<string> result = new List<string>();
            for(int i = 0; i < number; i++)
            {
                int[] num = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                List<string> data = new List<string>();
                for (int j = 0; j < num[0]; j++)
                    data.Add(Console.ReadLine());
                string str = "";
                for(int j = 0; j < num[1]; j++)
                {
                    int[] val = new int[4];
                    for (int k = 0; k < num[0]; k++)
                    {
                        if (data[k][j] == 'A')
                            val[0]++;
                        if (data[k][j] == 'C')
                            val[1]++;
                        if (data[k][j] == 'G')
                            val[2]++;
                        if (data[k][j] == 'T')
                            val[3]++;
                    }
                    int maxindex = 0;
                    for(int k = 1; k < 4;k++)
                        if (val[k] > val[maxindex])
                            maxindex = k;
                    if (maxindex == 0)
                        str += "A";
                    if (maxindex == 1)
                        str += "C";
                    if (maxindex == 2)
                        str += "G";
                    if (maxindex == 3)
                        str += "T";
                }
                result.Add(str);
                Console.WriteLine("");
            }
            foreach(string str in  result)
                Console.WriteLine(str);
            Console.ReadLine();
        }
    }
}
