using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.Web.UI;
using Microsoft.JScript;
using Microsoft.JScript.Vsa;
using System.Linq.Expressions;
using MSScriptControl;

namespace 四則運算器
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ScriptControl script = new ScriptControl();
            script.Language = "VBScript";
            txtAns.Text = "=" + Math.Round(double.Parse(script.Eval(txtData.Text).ToString()), 4).ToString();
        }
        string ConvertString(string text)
        {
            return text;
        }
    }
}
