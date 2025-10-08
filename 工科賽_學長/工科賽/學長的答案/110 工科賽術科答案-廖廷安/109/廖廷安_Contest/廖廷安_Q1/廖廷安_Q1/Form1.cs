using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;

namespace 廖廷安_Q1
{
    public partial class Form1 : Form
    {
        string[] numberArr = { "零", "壹", "貳", "叄", "肆", "伍", "陸", "柒", "捌", "玖" };
        string[] bigTen = { "", "萬", "億", "兆" };
        string[] smallTen = new[] { "", "拾", "佰", "仟" };
        string input, output;

        public Form1()
        {
            InitializeComponent();
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("zh-tw");
            Console.WriteLine(123456.ToString("###,###"));
        }

        private void btn_convert_Click(object sender, EventArgs e)
        {
            input = tb_input.Text.Trim();
            decimal number;
            if (input.Length > 13 || (number = Convert.ToDecimal(input)) < 0)
            {
                MessageBox.Show("超過範圍，請重新輸入");
                return;
            }

            lb_three.Text = "三位分隔數:" + number.ToString("###,###");

            //var original = number.ToString("####-####-####-####")
            //    .Split('-')
            //    .ToList()
            //    .Where(x => x != "").ToList();
            //var groups = original
            //    .Select((x, i) => new
            //    {
            //        val = x,
            //        index = i,
            //    })
            //    .ToList();
            //output = groups.Aggregate("", (a, b) =>
            //{
            //    var nums = b.val.ToCharArray()
            //    .Select((x, i) => new
            //    {
            //        val = Convert.ToInt32(x.ToString()),
            //        index = i
            //    })
            //    .ToList();
            //    a += nums.Aggregate("", (x, y) =>
            //    {
            //        var o = x;
            //        bool zero = false;
            //        try
            //        {
            //            var group = groups[b.index - 1].val;
            //            zero = group == "0000" && y.index == 0;
            //        }
            //        catch (Exception) { }
            //        if (zero)
            //        {
            //            o += numberArr[0];
            //        }
            //        if (y.val != 0)
            //        {
            //            o += numberArr[y.val] + smallTen[nums.Count - y.index - 1];
            //        }
            //        else if (y.val == 0 && y.index != nums.Count - 1 && nums.Any(z => z.val != 0 && y.index < z.index))
            //        {
            //            o += numberArr[y.val];
            //        }
            //        if (y.index == nums.Count - 1 && nums.Any(z => z.val != 0))
            //        {
            //            o += bigTen[groups.Count - b.index - 1];
            //        }
            //        return o;
            //    }, x => x);
            //    Console.WriteLine(a);
            //    return a;
            //});
            //output = Regex.Replace(output, @"零+", "零");
            //output = output.Trim('零');

            var bigGroup = new List<string>();
            while (input.Length > 0)
            {
                if (input.Length >= 4)
                {
                    var sub = input.Substring(input.Length - 4, 4);
                    bigGroup.Add(sub);
                    input = input.Remove(input.Length - 4, 4);
                }
                else
                {
                    bigGroup.Add(input);
                    input = "";
                }
            }
            bigGroup.Reverse();
            int index = 0;
            output = bigGroup.Aggregate("", (a, b) =>
            {
                var nums = b.ToCharArray().Select((x, i) => new
                {
                    index = i,
                    val = Convert.ToInt32(x.ToString())
                }).ToList();
                a += nums.Aggregate("", (x, y) =>
                {
                    string o = x;
                    bool zero = false;
                    try
                    {
                        var group = bigGroup[index - 1];
                        zero = group == "0000" && y.index == 0;
                    }
                    catch (Exception) { }
                    if (zero)
                    {
                        o += numberArr[0];
                    }
                    if (y.val != 0)
                    {
                        o += numberArr[y.val] + smallTen[nums.Count - y.index - 1];
                    }
                    else if (y.val == 0 && y.index != nums.Count - 1 && nums.Any((z) => z.val != 0 && y.index < z.index))
                    {
                        o += numberArr[0];
                    }
                    return o;
                });
                a += bigTen[bigGroup.Count - 1 - index];
                index += 1;
                return a;
            });
            output = System.Text.RegularExpressions.Regex.Replace(output, @"零+", "零");
            output = output.Trim('零');
            Console.WriteLine(output);
            lb_output.Text = output;
        }

        private void btn_clean_Click(object sender, EventArgs e)
        {
            input = "";
            output = "";
            lb_three.Text = "三位分隔數:";
            lb_output.Text = "輸出大寫";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
