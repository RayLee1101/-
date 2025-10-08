using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.IO;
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
            if (File.Exists("./out.txt"))
                File.Delete("./out.txt");

            var in1Stream = new StreamReader("./in1.txt");
            var in2Stream = new StreamReader("./in2.txt");
            var outputStream = new StreamWriter("./out.txt");
            var streamArray = new List<StreamReader> { in1Stream, in2Stream };

            streamArray.ForEach(x =>
            {
                var testCount = int.Parse(x.ReadLine().ToString());
                for(var i = 1; i<=testCount;i++)
                {
                    var inputCount = int.Parse(x.ReadLine().ToString());
                    var inputList = x.ReadLine().ToString().Split(',')
                    .Select(z => {
                        return int.Parse(z);
                    }).ToList();
                    var ans = 0;

                    for(var j = 1; j < inputCount; j++)
                    {
                        if(inputList[j] > inputList[j - 1])
                        {
                            ans += (inputList[j] - inputList[j - 1]) * 20;
                        } else
                        {
                            ans += (inputList[j - 1] - inputList[j]) * 10;
                        }
                    }

                    outputStream.WriteLine(ans.ToString());
                }
                outputStream.WriteLine();
                x.Close();
            });

            outputStream.Close();
        }
    }
}
