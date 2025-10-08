using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var in1Stream = new StreamReader("./in1.txt");
            var in2Stream = new StreamReader("./in2.txt");
            var outputStream = new StreamWriter("out.txt");
            var streamArray = new List<StreamReader> { in1Stream, in2Stream };

            streamArray.ForEach(x =>
            {
                var testCount = int.Parse(x.ReadLine());
                var targetList = x.ReadLine().Split(',').Select(z => int.Parse(z.ToString())).ToList();

                for (var i = 1; i <= testCount; i++)
                {
                    var result = new int[] { 0, 0, 0, 0 };
                    var selectList = x.ReadLine().Split(',').Select(z => int.Parse(z.ToString())).ToList();
                    GetAllList(selectList).ForEach(list =>
                    {
                        var count = 0;
                        targetList.ForEach(t =>
                        {
                            if (list.Contains(t))
                            {
                                count++;
                            }
                        });

                        if (count >= 2)
                        {
                            result[count - 2]++;
                        }
                    });

                    outputStream.WriteLine(String.Join(",", result));
                }

                outputStream.WriteLine();

                x.Close();
            });

            outputStream.Close();
        }

        private List<List<int>> GetAllList(List<int> selectList)
        {
            var result = new List<List<int>>();
            for (int i = 0; i<6; i++)
            {
                var list = new List<int>();
                for (int j = 0; j < 6; j++)
                {
                    if(i != j)
                    {
                        list.Add(selectList[j]);
                    }
                }

                result.Add(list);
            }

            return result;
        }
    }
}
