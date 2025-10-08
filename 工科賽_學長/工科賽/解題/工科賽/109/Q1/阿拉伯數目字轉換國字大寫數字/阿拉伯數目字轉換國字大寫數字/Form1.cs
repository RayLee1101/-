using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 阿拉伯數目字轉換國字大寫數字
{
    public partial class Form1 : Form
    {
        private static Dictionary<long, string> numMap;

        public Form1()
        {
            InitializeComponent();

            numMap = new Dictionary<long, string>();
            numMap.Add(0, "零");
            numMap.Add(1, "壹");
            numMap.Add(2, "貳");
            numMap.Add(3, "叁");
            numMap.Add(4, "肆");
            numMap.Add(5, "伍");
            numMap.Add(6, "陸");
            numMap.Add(7, "柒");
            numMap.Add(8, "捌");
            numMap.Add(9, "玖");
            numMap.Add(10, "拾");
            numMap.Add(100, "佰");
            numMap.Add(1000, "仟");
            numMap.Add(10000, "萬");
            numMap.Add(100000, "拾萬");
            numMap.Add(1000000, "佰萬");
            numMap.Add(10000000, "仟萬");
            numMap.Add(100000000, "億");
            numMap.Add(1000000000, "拾億");
            numMap.Add(10000000000, "佰億");
            numMap.Add(100000000000, "仟億");
            numMap.Add(1000000000000, "兆");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtInput.Text = "";
            txtResult.Text = "";
            txtThreeResult.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var input = txtInput.Text.ToString();
            if(input.isEmpty())
            {
                MessageBox.Show("Input can't empty.", this.Text);
                return;
            }

            if(input.Length > 14 || input.toInt() < 0)
            {
                txtResult.Text = "超過範圍，請重新輸入";
                return;
            }

            #region three split
            var reverseStr = new String(input.Reverse().ToArray());
            var threeStringBuilder = new StringBuilder();
            for (int i = 0; i < reverseStr.Length; i++)
            {
                if(i % 3 == 0)
                {
                    threeStringBuilder.Append(",");
                }
                threeStringBuilder.Append(reverseStr[i]);
            }

            txtThreeResult.Text = new String(threeStringBuilder.ToString().Reverse().ToArray()).TrimEnd(',');
            #endregion

            #region change to chinese number

            var resultString = new StringBuilder();
            getChinese(ref resultString, input);
            txtResult.Text = resultString.ToString();
            #endregion
        }

        public static void getChinese(ref StringBuilder resultString, string input)
        {
            if (input.Length == 0)
                return;


            resultString.Append(numMap[input[0].ToString().toInt()]);
            var temp = numMap.FirstOrDefault((k) => input.Length == k.Key.ToString().Length);

            resultString.Append(temp.Value);
            
            var removeNum = temp.Key * input[0].ToString().toInt();

            var next = getLessNumStr(input, removeNum.ToString());

            if (next.isEmpty())
                return; 

            if (next[0].ToString().toInt() == 0)
            {
                resultString.Append("零");
            
                while (next[0].ToString().toInt() != 0)
                {
                    next.Remove(0, 1);
                }
            }
            
            getChinese(ref resultString, next);
        }

        public static string getLessNumStr(string origin, string removeNum)
        {
            var result = new StringBuilder();
            var isRemove = true;
            for (int i = 0; i < origin.Length; i++)
            {
                if(origin[i] != removeNum[i])
                {
                    isRemove = false;
                }

                if(!isRemove)
                {
                    result.Append(origin[i]);
                }
            }

            return result.ToString();
        }
    }

    static class Externsion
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
