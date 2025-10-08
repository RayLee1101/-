using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 最短路徑
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] graph = new int[,] { { 0, 1, 12, 0, 0, 0 },
                                        { 0, 0, 9, 3, 0, 0 },
                                        { 0, 0, 0, 0, 5, 0 },
                                        { 0, 0, 4, 0, 13, 15 },
                                        { 0, 0, 0, 0, 0, 4 },
                                        { 0, 0, 0, 0, 0, 0 }};            
        }
    }
}
