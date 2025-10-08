using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _101_2
{
    class Program
    {
        static double[,] m = new double[3, 3];
        static double[,] b = new double[3, 3];
        static double[] w = new double[3];
        static string[] t1, t2, t3;
        static void Main(string[] args)
        {
            Doit();
            while (Console.ReadLine().ToUpper() == "Y")
            {
                Doit();
            }
        }
        static void Doit()
        {
            Console.WriteLine("輸入比值:");
            m[0, 0] = 1;
            m[1, 1] = 1;
            m[2, 2] = 1;
            Console.Write("請輸入「專業能力」對「通識素養」的指標比值(輸入2個數值):");
            t1 = Console.ReadLine().Split(' ');
            m[0, 1] = Convert.ToDouble(t1[0]) / Convert.ToDouble(t1[1]);
            m[1, 0] = Convert.ToDouble(t1[1]) / Convert.ToDouble(t1[0]);
            Console.Write("請輸入「專業能力」對「合群性」的指標比值(輸入2個數值):");
            t2 = Console.ReadLine().Split(' ');
            m[0, 2] = Convert.ToDouble(t2[0]) / Convert.ToDouble(t2[1]);
            m[2, 0] = Convert.ToDouble(t2[1]) / Convert.ToDouble(t2[0]);
            Console.Write("請輸入「通識素養」對「合群性」的指標比值(輸入2個數值):");
            t3 = Console.ReadLine().Split(' ');
            m[1, 2] = Convert.ToDouble(t3[0]) / Convert.ToDouble(t3[1]);
            m[2, 1] = Convert.ToDouble(t3[1]) / Convert.ToDouble(t3[0]);

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(m[i, j].ToString("0.000") + "  ");
                }
                Console.WriteLine();
            }
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    b[i, j] = m[i, j] / (m[0, j] + m[1, j] + m[2, j]);
                }
            }
            Console.Write("顯示指標的權重:");
            for (int i = 0; i < 3; i++)
            {
                w[i] = (b[i, 0] + b[i, 1] + b[i, 2]) / 3;
                Console.Write("w" + (i + 1).ToString() + ":" + w[i].ToString("0.000") + " ");
            }
            Console.WriteLine();
            double max = 0;
            for (int i = 0; i < 3; i++)
            {
                max += w[i] * (m[0, i] + m[1, i] + m[2, i]);
            }
            Console.WriteLine("顯示最大特徵值 LundaMax=" + max.ToString("0.000"));
            double CR = (max - 3) / ((3 - 1) * 0.58);
            Console.WriteLine("顯示一致性比率 CR=" + CR.ToString("0.000") + "。CR" + (CR < 0.1 ? "小於0.1 ， 符合一致性。" : "大於等於0.1 ， 不符合一致性。"));
            Console.WriteLine("繼續否？(y or n)");
        }
    }
}
