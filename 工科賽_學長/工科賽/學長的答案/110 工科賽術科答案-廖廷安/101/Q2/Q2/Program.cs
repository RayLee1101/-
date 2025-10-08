using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    class Program
    {
        static void Main(string[] args)
        {
            string con = "y";
            while (con == "y")
            {
                double[,] A = new double[3, 3];
                Console.WriteLine("輸入比值：");
                Console.Write("請輸入「專業能力」對「通識素養」的指標比值(輸入2個數值)：");
                var split = Console.ReadLine().Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                while (split.Last() > 1)
                {
                    split = split.Select(x => x / split.Last()).ToList();
                }
                double a11 = split[1];
                double a12 = split[0];
                Console.Write("請輸入「專業能力」對「合群性」的指標比值(輸入2個數值)：");
                split = Console.ReadLine().Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                while (split.Last() > 1)
                {
                    split = split.Select(x => x / split.Last()).ToList();
                }
                double a13 = split[0];
                if (split[1] != a11)
                {
                    a12 *= (split[1] / a11);
                }
                a11 = split[1];
                Console.Write("請輸入「通識素養」對「合群性」的指標比值(輸入2個數值)：");
                split = Console.ReadLine().Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                while (split.Last() > 1)
                {
                    split = split.Select(x => x / split.Last()).ToList();
                }
                double a33 = split[1];
                double a23 = split[0];

                A[0, 0] = a11;
                A[0, 1] = a12;
                A[0, 2] = a13;
                A[1, 2] = a23;
                A[2, 2] = a33;
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 1; j < 3; j++)
                    {
                        if (i == j)
                        {
                            A[j, i] = 1;
                            continue;
                        }
                        A[j, i] = 1 / A[i, j];
                    }
                }
                Console.WriteLine("顯示比值矩陣：");
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write(A[i, j].ToString("0.000") + " ");
                    }
                    Console.WriteLine();
                }
                double[,] B = new double[3, 3];
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        double u = A[i, j];
                        double sum = 0d;
                        for (int k = 0; k < 3; k++)
                        {
                            sum += A[k, j];
                        }
                        B[i, j] = u / sum;
                    }
                }
                double[] w = new double[3];
                for (int i = 0; i < 3; i++)
                {
                    double sum = 0d;
                    for (int j = 0; j < 3; j++)
                    {
                        sum += B[i, j];
                    }
                    w[i] = sum / 3d;
                }
                double max = 0d;
                for (int i = 0; i < 3; i++)
                {
                    double sum = 0;
                    for (int j = 0; j < 3; j++)
                    {
                        sum += A[j, i];
                    }
                    max += w[i] * sum;
                }
                double cr = (max - 3) / ((3 - 1) * 0.58);
                Console.WriteLine($"顯示指標的權重：w1:{w[0].ToString("0.000")} w2:{w[1].ToString("0.000")} w3:{w[2].ToString("0.000")}");
                Console.WriteLine($"顯示最大特徵值 LundaMax={max.ToString("0.000")}");
                Console.WriteLine($"顯示一致性比率 CR={cr.ToString("0.000")}。" + (cr > 0.1 ? "CR大於0.1，不符合一致性" : "CR小於0.1，符合一致性"));
                Console.WriteLine("繼續否？(y or n)");
                con = Console.ReadLine();
            }
        }
    }
}
