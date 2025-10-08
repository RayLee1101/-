using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.JScript.Vsa;
using Microsoft.JScript;

namespace 四則運算
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] data = txtData.Text.Split(' ').Select(x => int.Parse(x)).ToArray();
            int result = int.Parse(txtResult.Text);
            List<string> stack = new List<string>();
            for (int i = 0; i < data.Length; i++)
                stack.Add(data[i].ToString());
            lblResult.Text = "NO EXPRESSION";
            CalculateString(stack, result);
        }
        int ans = 0;
        string[] operands = new string[] { "+", "-", "*", "/" };
        public void CalculateString(List<string> stack, int result)
        {
            if(stack.Count == 1)
            {
                double now = double.Parse(Eval.JScriptEvaluate(stack.First(), VsaEngine.CreateEngine()).ToString());
                if(Math.Floor(now) == now)
                {
                    if((int)now == result)
                        lblResult.Text = "運算式結果：" + stack.First() + "=" + result.ToString();
                }
                return;
            }
            string num1 = stack[0];
            string num2 = stack[1];
            stack.RemoveAt(0);
            stack.RemoveAt(0);
            for (int i = 0; i < operands.Length; i++)
            {
                stack.Insert(0, num1 + operands[i] + num2);
                CalculateString(new List<string>(stack), result);
                stack.RemoveAt(0);
            }
        }
    }
}
