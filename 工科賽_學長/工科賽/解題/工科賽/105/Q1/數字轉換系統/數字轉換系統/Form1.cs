using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 數字轉換系統
{
    public partial class Form1 : Form
    {
        private List<string> alphaList = new List<string>()
        {
            "A","B","C","D","E", "F", "G", "H", "I", "J", "K"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var input = txtInput.Text;
            var _base = txtBase.Text;
            if(input.isEmpty() || _base.isEmpty())
            {
                MessageBox.Show("Content can't empty.", this.Text);
                return;
            }

            var target = input.toInt();
            var numBase = _base.toInt();
            var resultNum = new List<string>();

            while(target != 0)
            {
                var remainder = Math.Abs(target % numBase);
                if(target < 0 && Math.Abs(target) < Math.Abs(numBase))
                {
                    remainder = target - numBase;
                }

                target = (target - remainder) / numBase;
                resultNum.Add(Convert.ToString(remainder, 16));
            }

            resultNum.Reverse();
            txtResult.Text = String.Join("", resultNum);
        }
    }

    static class Extension
    {
        public static bool isEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }
        
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}
