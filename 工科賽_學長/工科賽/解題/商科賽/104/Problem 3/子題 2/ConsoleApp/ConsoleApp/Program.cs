using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var in1Stream = new StreamReader("in1.txt");
            var in2Stream = new StreamReader("in2.txt");
            var outStream = new StreamWriter("out.txt");
            var streamList = new List<StreamReader> { in1Stream, in2Stream };
            streamList.ForEach(stream =>
            {
                var count = stream.ReadLine().toInt();
                for (int i = 0; i < count; i++)
                {
                    var rectSize = stream.ReadLine().Split(',').Select(x => x.toInt()).ToList();
                    var rAHeight = rectSize[0];
                    var rAWidth = rectSize[1];
                    var rBHeight = rectSize[2];
                    var rBWidth = rectSize[3];
                    var rA = new int[rAHeight, rAWidth];
                    var rB = new int[rBHeight, rBWidth];
                    var rAns = new int[rAHeight, rBWidth];
                    var is9999InA = true;
                    var targetX = 0;
                    var targetY = 0;

                    // input rA value
                    for (int j = 0; j < rAHeight; j++)
                    {
                        var line = stream.ReadLine().Replace("	", " ").Split(' ').Select(x => x.toInt()).ToList();

                        for (int k = 0; k < rAWidth; k++)
                        {
                            var value = line[k];
                            rA[j,k] = value;
                            if(value == 9999)
                            {
                                is9999InA = true;
                                targetX = j;
                                targetY = k;
                            }
                        }
                    }

                    // input rB value
                    for (int j = 0; j < rBHeight; j++)
                    {
                        var line = stream.ReadLine().Replace("	"," ").Split(' ').Select(x => x.toInt()).ToList();

                        for (int k = 0; k < rBWidth; k++)
                        {
                            var value = line[k];
                            rB[j, k] = value;
                            if (value == 9999)
                            {
                                is9999InA = false;
                                targetX = j;
                                targetY = k;
                            }
                        }
                    }

                    // input rAns value
                    for (int j = 0; j < rAHeight; j++)
                    {
                        var line = stream.ReadLine().Replace("	", " ").Split(' ').Select(x => x.toInt()).ToList();

                        for (int k = 0; k < rBWidth; k++)
                        {
                            rAns[j, k] = line[k];
                        }
                    }

                    if(is9999InA)
                    {
                        var row = 0;
                        var isZero = true;
                        while(isZero)
                        {
                            var isNotZero = true;
                            for (int k = 0; k < rBHeight; k++)
                            {
                                if (rB[k, row] == 0)
                                {
                                    isNotZero = false;
                                    row++;
                                    break;
                                }
                            }

                            isZero = !isNotZero;
                        }


                        var result = rAns[targetX, row];
                        var dividerValue = 0;
                        for (int j = 0; j < rAWidth; j++)
                        {
                            if(j != targetY)
                            {
                                result -= rA[targetX, j] * rB[j, row];
                            } else
                            {
                                dividerValue = rB[j, row];
                            }
                        }

                        result /= dividerValue;
                        Console.WriteLine(result);
                        outStream.WriteLine(result);
                    } else
                    {
                        var column = 0;
                        var isZero = true;
                        while (isZero)
                        {
                            var isNotZero = true;
                            for (int k = 0; k < rAWidth; k++)
                            {
                                if (rA[column, k] == 0)
                                {
                                    isNotZero = false;
                                    column++;
                                    break;
                                }
                            }

                            isZero = !isNotZero;
                        }

                        var result = rAns[column, targetY];
                        var dividerValue = 0;
                        for (int j = 0; j < rBHeight; j++)
                        {
                            if (j != targetX)
                            {
                                result -= rA[column, j] * rB[j, targetY];
                            }
                            else
                            {
                                dividerValue = rA[column, j];
                            }
                        }

                        result /= dividerValue;
                        Console.WriteLine(result);
                        outStream.WriteLine(result);
                    }
                }
                Console.WriteLine();
                outStream.WriteLine();
                stream.Close();
            });

            outStream.Close();
            Console.ReadKey();
        }
    }

    static class Extensions
    {
        public static int toInt(this object obj)
        {
            return Convert.ToInt32(obj);
        }
    }
}
