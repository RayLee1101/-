using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace _106_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        class Practice
        {
            public double[] x;
            public double y;
            public Practice(double x1, double x2, double x3, double y)
            {
                this.x = new double[] { x1, x2, x3 };
                this.y = y;
            }
        }
        List<Practice> data = new List<Practice>();
        private void 檔案ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Directory.GetCurrentDirectory();
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(ofd.FileName);
                data = new List<Practice>();
                string row = "";
                while((row = sr.ReadLine()) != null)
                {
                    string[] dat = row.Split(' ');
                    double[] x = dat[0].Trim(new char[] { '(', ')' }).Split(',').Select(y => double.Parse(y)).ToArray();
                    data.Add(new Practice(x[0], x[1], x[2], double.Parse(dat[1])));
                    ListViewItem lvi = new ListViewItem(new string[] { x[0].ToString(), x[1].ToString(), x[2].ToString(), dat[1] });
                    lvlData.Items.Add(lvi);
                }
                sr.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double percent = double.Parse(txtPercent.Text);
            double[] weight = txtWeight.Text.Split(';').Select(y => double.Parse(y)).ToArray();
            int times = int.Parse(txtTimes.Text);
            for (int tt = 0; tt < times; tt++)
            {
                int E = 0;
                for (int i = 0; i < data.Count; i++)
                {
                    double f = weight[0] * data[i].x[0] + weight[1] * data[i].x[1] + weight[2] * data[i].x[2];
                    int ans = sign(Math.Pow(f, i + 1));
                    if (ans != data[i].y)
                    {
                        double[] new_weight = new double[] { 0, 0, 0 };
                        new_weight[0] = weight[0] + Math.Round(percent * (data[i].y - sign(f)) * data[i].x[0], 1);
                        new_weight[1] = weight[1] + Math.Round(percent * (data[i].y - sign(f)) * data[i].x[1], 1);
                        new_weight[2] = weight[2] + Math.Round(percent * (data[i].y - sign(f)) * data[i].x[2], 1);
                        weight = new_weight.Select(x => Math.Round(x, 2)).ToArray();
                    }
                    E += (int)(0.5 * Math.Pow(Math.Abs(Math.Pow(data[i].y, i + 1) - ans), 2));
                }
                if (E == 0)
                    break;
            }
            txtAns.Text = String.Join(";", weight.Select(x => x.ToString("0.00")));
        }

        /// <summary>
        /// 算輸出指令
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        int sign(double n)
        {
            return n >= 0 ? 1 : -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double[] weight = txtAns.Text.Split(';').Select(x => double.Parse(x)).ToArray();
            double[] test = txtQuest.Text.Split(';').Select(x => double.Parse(x)).ToArray();
            double f = 0;
            for (int i = 0; i < 3; i++)
            {
                f += weight[i] * test[i];
            }
            int ans = sign(f);
            lblMessage.Text = $"機器人向:{ans}({(ans == 1 ? "左" : "右")})";
        }
    }
}
