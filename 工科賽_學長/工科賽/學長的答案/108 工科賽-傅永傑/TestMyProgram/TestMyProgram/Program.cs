using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace TestMyProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            CarPooling(new int[][]
            {
                new int[] { 2,1,5 },
                new int[] { 3,3,7 }
            },
            4);
        }
        static public bool CarPooling(int[][] trips, int capacity)
        {
            Dictionary<int, int> dictionary = new Dictionary<int, int>();
            for (int i = 0; i < trips.Length; i++)
            {
                for (int j = trips[i][1]; j <= trips[i][2]; j++)
                {
                    if (dictionary.ContainsKey(j))
                    {
                        dictionary[j] += trips[i][0];
                        if (dictionary[j] > capacity)
                            return false;
                    }
                    else
                        dictionary.Add(j, trips[i][0]);
                }
            }
            return true;
        }
    }
}
