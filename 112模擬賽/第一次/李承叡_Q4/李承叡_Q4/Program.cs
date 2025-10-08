using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class inversematrix
    {
        public static float DetValue(float[,] matrix)//求某矩陣的行列式
        {
            float sum = 0;
            int sign = 1;
            if (matrix.GetLength(0) == 2)//遞歸出口
            {
                return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
            }
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                float[,] tempmatrix = new float[matrix.GetLength(0) - 1, matrix.GetLength(1) - 1];
                for (int j = 0; j < matrix.GetLength(0) - 1; j++)
                {
                    for (int k = 0; k < matrix.GetLength(1) - 1; k++)

                    {

                        tempmatrix[j, k] = matrix[j + 1, k >= i ? k + 1 : k];
                    }
                }
                sum += sign * matrix[0, i] * DetValue(tempmatrix);//遞歸，調用函數自身
                sign = sign * (-1);
            }
            return sum;
        }
        public static float[,] BSmatrix(float[,] matrix)//求某矩陣的伴隨矩陣
        {
            int sign = 1;
            float[,] bsmatrix = new float[matrix.GetLength(0), matrix.GetLength(1)];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    float[,] tempmatrix = new float[matrix.GetLength(0) - 1, matrix.GetLength(1) - 1];
                    for (int k = 0; k < matrix.GetLength(0) - 1; k++)
                    {
                        for (int m = 0; m < matrix.GetLength(1) - 1; m++)
                        {
                            tempmatrix[k, m] = matrix[k >= i ? k + 1 : k, m >= j ? m + 1 : m];
                        }
                    }
                    bsmatrix[j, i] = sign * DetValue(tempmatrix);
                    sign = sign * -1;
                }
            }
            return bsmatrix;
        }
        public static void DisplayMatrix(float[,] matrix)//顯示矩陣
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write("{0,10:f2}", matrix[i, j]);
                }
                Console.WriteLine();
            }
        }
        public static float[,] KNmatrix(float[,] matrix)//求某矩陣的逆矩陣
        {
            float[,] tempmatrixout = new float[matrix.GetLength(0), matrix.GetLength(1)];
            float[,] tempmatrixin = new float[matrix.GetLength(0), matrix.GetLength(1)];
            tempmatrixin = BSmatrix(matrix);
            float valuein = DetValue(matrix);
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    tempmatrixout[i, j] = tempmatrixin[i, j] / valuein;
                }
            }
            return tempmatrixout;
        }
        static void Main(string[] args)
        {
            float[,] test = new float[,] { { 3,0,2}, { 2,0,-2}, { 0,1,1 } };
            float[,] resultmatrix = new float[test.GetLength(0), test.GetLength(1)];
            resultmatrix = KNmatrix(test);
            Console.WriteLine("求得逆矩陣爲:");
            DisplayMatrix(resultmatrix);
            Console.ReadLine();

        }
    }
}