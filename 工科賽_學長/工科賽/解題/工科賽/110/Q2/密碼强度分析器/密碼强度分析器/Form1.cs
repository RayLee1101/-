using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 密碼强度分析器
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtInput.Text = "";
            txtLength.Text = "";
            txtResult.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var input = txtInput.Text;
            var numCount = input.ToList().Count(x => Char.IsNumber(x));
            var alphaCount = input.ToList().Count(x => Char.IsLetter(x));

            txtLength.Text = $"{alphaCount},{numCount}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var input = txtInput.Text;
            var numCount = input.Count(x => char.IsNumber(x));
            var alphaCount = input.Count(x => char.IsLetter(x));

            try
            {
                if (input.Length > 12)
                {
                    if(numCount > 0 && alphaCount > 0)
                    {
                        if(numCount < alphaCount)
                        {
                            txtResult.Text = "strong";
                            return;
                        }
                    }
                }
                throw new Exception();
            }
            catch
            {
                checkWeakPassword();
            }
        }

        private void checkWeakPassword()
        {
            var input = txtInput.Text;
            var numCount = input.Count(x => char.IsNumber(x));
            var alphaCount = input.Count(x => char.IsLetter(x));

            if (input.Length >= 8 && input.Length <= 12)
            {
                txtResult.Text = "weak";
            }
            else if (input.Length == alphaCount || input.Length == numCount)
            {
                txtResult.Text = "weak";
            }
            else if (alphaCount < numCount)
            {
                txtResult.Text = "weak";
            }
        }
    }
}
