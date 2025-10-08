using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 大數據之資料處理
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "txt file(*.txt)|*.txt";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var file = new StreamReader(openFileDialog.FileName);
                var originText = file.ReadToEnd();
                txtBefore.Text = originText;

                var result = new List<String>();
                originText.Split(new char[] { '/', ' ' }).ToList().ForEach(x =>
                {


                    var numIndex = x.IndexOf("(");
                    if(numIndex == -1)
                    {
                        result.Add(x);
                    } 
                    else
                    {
                        var numChar = x[numIndex - 1].ToString();
                        var num = 0;
                        if (int.TryParse(numChar, out num))
                        {
                            result.Add(x.Split('(').First());
                            result.Add(x.Split('(').Last().TrimEnd(')'));
                        } else
                        {
                            result.Add(x);
                        }
                    }
                });

                txtAfter.Text = String.Join("\r\n", result);
            }
        }
    }
}
