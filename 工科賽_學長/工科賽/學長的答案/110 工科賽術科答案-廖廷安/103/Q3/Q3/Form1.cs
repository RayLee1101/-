using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q3
{
    public partial class Form1 : Form
    {
        string result;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Text = "";
                }
            }
            Random random = new Random(Guid.NewGuid().GetHashCode());
            textBox1.Text = MyClass.IntToBinary(random.Next(-128, 128));
            textBox2.Text = MyClass.IntToBinary(random.Next(-128, 128));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            result = "";
            int curr = 0;
            for (int i = 7; i >= 0; i--)
            {
                int a1 = Convert.ToInt32(textBox1.Text.Substring(i, 1));
                int a2 = Convert.ToInt32(textBox2.Text.Substring(i, 1));
                int a3 = a1 + a2 + curr;
                result += a3 % 2;
                curr = a3 / 2;
            }
            textBox3.Text = new string(result.Substring(0, 8).Reverse().ToArray());
            if (MyClass.BinaryToInt(textBox1.Text) < 0 && MyClass.BinaryToInt(textBox2.Text) < 0 && MyClass.BinaryToInt(textBox3.Text) > 0)
            {
                textBox4.Text = "underflow";
            }
            if (MyClass.BinaryToInt(textBox1.Text) > 0 && MyClass.BinaryToInt(textBox2.Text) > 0 && MyClass.BinaryToInt(textBox3.Text) < 0)
            {
                textBox4.Text = "overflow";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox8.Text = MyClass.BinaryToInt(textBox1.Text).ToString();
            textBox7.Text = MyClass.BinaryToInt(textBox2.Text).ToString();
            textBox6.Text = MyClass.BinaryToInt(textBox3.Text).ToString();
            if (textBox4.Text != "")
            {
                switch(textBox4.Text)
                {
                    case "overflow":
                        textBox5.Text = "溢位";
                        break;
                    case "underflow":
                        textBox5.Text = "不足位";
                        break;
                }
            }
        }
    }

    public class MyClass
    {
        public static string IntToBinary(int input)
        {
            string result = input > 0 ? "0" : "1";
            input = Convert.ToInt32(Math.Abs(input));
            if (result == "1")
            {
                return result + Convert.ToString(128 - input, 2).PadLeft(7, '0');
            }
            return result +  Convert.ToString(input, 2).PadLeft(7, '0');
        }

        public static int BinaryToInt(string input)
        {
            int a = input.Substring(0, 1) == "1" ? -1 : 1;
            input = input.Substring(1, input.Length - 1);
            int result = Convert.ToInt32(input, 2);
            if (a > 0)
            {
                return result;
            }
            return (128 - result) * -1;
        }
    }
}
