using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q6
{
    public partial class Form1 : Form
    {
        List<List<Meal>> meals;
        Person person;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            meals = new List<List<Meal>>();
            List<Meal> ms = new List<Meal>()
            {
                new Meal()
                {
                    Name = "蕃茄雞肉義大利麵",
                    Price = 75
                },
                new Meal()
                {
                    Name = "羅勒海鮮義大利麵",
                    Price = 70
                },
                new Meal()
                {
                    Name = "奶油燻雞義大利麵",
                    Price = 65
                },
                new Meal()
                {
                    Name = "白酒蛤蠣義大利麵",
                    Price = 80
                }
            };
            meals.Add(ms);
            ms = new List<Meal>()
            {
                new Meal()
                {
                    Name = "水果優格沙拉",
                    Price = 45
                },
                new Meal()
                {
                    Name = "生春捲沙拉",
                    Price = 40
                },
                new Meal()
                {
                    Name = "筊白筍青蔬沙拉",
                    Price = 50
                },
                new Meal()
                {
                    Name = "牛蕃茄沙拉",
                    Price = 40
                }
            };
            meals.Add(ms);
            ms = new List<Meal>()
            {
                new Meal()
                {
                    Name = "大蒜蛤蜊湯",
                    Price = 45
                },
                new Meal()
                {
                    Name = "蕃茄海鮮湯",
                    Price = 40
                },
                new Meal()
                {
                    Name = "吟釀味噌湯",
                    Price = 40
                },
                new Meal()
                {
                    Name = "元氣牛肉湯",
                    Price = 50
                }
            };
            meals.Add(ms);
            ms = new List<Meal>()
            {
                new Meal()
                {
                    Name = "原燒冰淇淋",
                    Price = 40
                },
                 new Meal()
                 {
                     Name = "桂花紅豆湯",
                     Price = 45
                 },
                  new Meal()
                  {
                      Name = "白玉紫米",
                      Price = 40
                  },
                  new Meal()
                  {
                      Name = "黑糖奶酪",
                      Price = 35
                  }
            };
            meals.Add(ms);
            person = new Person() { Index = 0 };

            foreach (ToolStripMenuItem menuItem in menuStrip1.Items)
            {
                foreach (ToolStripItem item in menuItem.DropDownItems)
                {
                    item.Click += Item_Click;
                }
            }
        }

        private void Item_Click(object sender, EventArgs e)
        {
            ToolStripItem item = (ToolStripItem)sender;
            string tag = item.Tag.ToString();
            var split = tag.Split(' ').Select(x => Convert.ToInt32(x) - 1).ToList();
            if (!person.Meals.ToList().Any(x => x == null))
            {
                person = new Person()
                {
                    Index = 1,
                };
            }

            if (person.Meals[split[0]] != null)
            {
                return;
            }
            person.Meals[split[0]] = meals[split[0]][split[1]];
            Show(person);
        }

        private void Show(Person p)
        {
            GroupBox groupBox = p.Index == 0 ? groupBox1 : groupBox2;
            FlowLayoutPanel flowLayoutPanel = p.Index == 0 ? flowLayoutPanel1 : flowLayoutPanel2;
            flowLayoutPanel.Controls.Clear();
            p.Meals.ToList().ForEach(x =>
            {
                Panel panel = new Panel()
                {
                    Width = flowLayoutPanel1.Size.Width / 2,
                    Height = (flowLayoutPanel1.Size.Height - 20) / 2,
                    Margin = new Padding(0),
                    Padding = new Padding(0)
                };
                flowLayoutPanel.Controls.Add(panel);
                if (x != null)
                {
                    Label label = new Label()
                    {
                        Text = x.Name + "(" + x.Price + "元)",
                        Dock = DockStyle.Top
                    };
                    PictureBox picture = new PictureBox()
                    {
                        Image = Image.FromFile($"{Application.StartupPath}\\food\\{x.Name}.jpg"),
                        Dock = DockStyle.Fill,
                        SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
                    };
                    panel.Controls.Add(label);
                    panel.Controls.Add(picture);
                }
            });
            flowLayoutPanel.Controls.Add(new Label()
            {
                Dock = DockStyle.Bottom,
                Text = $"總價{p.Meals.Where(x => x != null).Sum(x => x.Price)}元",
                AutoSize = false
            });
        }
    }

    public class Meal
    {
        public string Name { get; set; }
        public int Price { get; set; }
    }

    public class Person
    {
        public int Index { get; set; }
        public Meal[] Meals { get; set; }
        public Person()
        {
            this.Meals = new Meal[4];
        }
    }
}
