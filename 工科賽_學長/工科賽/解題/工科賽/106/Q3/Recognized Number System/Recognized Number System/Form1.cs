using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Recognized_Number_System
{
    public partial class Form1 : Form
    {
        private PictureBox[] picBoxs = new PictureBox[7];
        private List<Number> numList = new List<Number>()
        {
            new Number
            {
                list = new List<int> {1,1,1,1,1,1,0},
                num = 0
            },
            new Number
            {
                list = new List<int> {0,1,1,0,0,0,0},
                num = 1
            },
            new Number
            {
                list = new List<int> {0,0,0,0,1,1,0},
                num = 1
            },
            new Number
            {
                list = new List<int> {1,1,0,1,1,0,1},
                num = 2
            },
            new Number
            {
                list = new List<int> {1,1,1,1,0,0,1},
                num = 3
            },
            new Number
            {
                list = new List<int> {0,1,1,0,0,1,1},
                num = 4
            },
            new Number
            {
                list = new List<int> {1,0,1,1,0,1,1},
                num = 5
            },
            new Number
            {
                list = new List<int> {1,0,1,1,1,1,1},
                num = 6
            },
            new Number
            {
                list = new List<int> {0,0,1,1,1,1,1},
                num = 6
            },
            new Number
            {
                list = new List<int> {1,1,1,0,0,0,0},
                num = 7
            },
            new Number
            {
                list = new List<int> {1,1,1,1,1,1,1},
                num = 8
            },
            new Number
            {
                list = new List<int> {1,1,1,1,0,1,1},
                num = 9
            },
            new Number
            {
                list = new List<int> {1,1,1,0,0,1,1},
                num = 9
            },
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach(Control control in Controls)
            {
                if(control is PictureBox)
                {
                    var tag = control.Tag.ToString().toInt();
                    control.Click += picClick;
                    picBoxs[tag] = (PictureBox)control;
                }
            }
        }

        private void picClick(object sender, EventArgs e)
        {
            var control = (PictureBox)sender;
            control.BackColor = control.BackColor == Color.White ? Color.Black : Color.White;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var random = new Random(Guid.NewGuid().GetHashCode());
            picBoxs.ToList().ForEach(x =>
            {
                var value = random.Next(0, 2);
                x.BackColor = value == 0 ? Color.White : Color.Black;
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var list = new List<int>();
            picBoxs.ToList().ForEach(x =>
            {
                var index = picBoxs.ToList().IndexOf(x);
                list.Add(picBoxs[index].isSelect() ? 1 : 0);
            });

            var target = numList.FirstOrDefault(x => string.Join("", x.list) == string.Join("", list));
            if(target == null)
            {
                txtNumber.Text = "非數字";
                return;
            }
            txtNumber.Text = target.num.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    class Number
    {
        public List<int> list;
        public int num;
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }

        public static bool isSelect(this PictureBox pic)
        {
            return pic.BackColor == Color.Black;
        }
    }
}
