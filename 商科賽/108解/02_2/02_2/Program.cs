using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace _02_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            int number = Convert.ToInt32(Console.ReadLine());
            List<double> result = new List<double>();
            for(int i  = 0; i < number; i++)
            {
                Program program = new Program();
                int[] data = Console.ReadLine().Split(' ').Select(x => int.Parse(x)).ToArray();
                //double res = program.fun(data);
                result.Add((int)BigInteger.ModPow(data[0], data[1], data[2]));
            }
            foreach(double i in result) 
                Console.WriteLine(i.ToString());
            Console.ReadLine();
        }
        //public double fun(int[] data)
        //{
        //    int num = 1;
        //    if (data[1] == 1)
        //        return data[0] % data[2];
        //    else if (data[1] == 0)
        //        return 1;
        //    else
        //    {
        //        while (Math.Pow(data[0], num) < data[2] || data[1] % num == 0)
        //            num++;
        //        data[1] -= num;
        //        if (data[1] <= 0)
        //        {
        //            data[1] += num;
        //            return Math.Pow(data[0], data[1]) % data[2];
        //        }
        //        return (Math.Pow(data[0], num) * fun(data)) % 3;
        //    }
        //}
    }
}
