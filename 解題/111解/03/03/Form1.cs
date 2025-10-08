using System.Drawing;
using System.Drawing.Imaging;

namespace _03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<List<Color>> px = new List<List<Color>>();
        List<List<Color>> old = new List<List<Color>>();
        List<Color> color = new List<Color>() { Color.Black, Color.Yellow, Color.Pink, Color.Blue, Color.Brown, Color.Green, Color.SaddleBrown, Color.Purple, Color.Orange, Color.Gray, Color.LightBlue, Color.Red };
        Random rand = new Random();
        private void button1_Click(object sender, EventArgs e)
        {
            start();
            px.Clear();
            for (int i = 0; i < 4; i++)
            {
                List<Color> list = new List<Color>();
                for (int j = 0; j < 4; j++)
                {
                    list.Add(color[rand.Next(11)]);
                }
                px.Add(list);
            }
            end();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            start();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    px[i][j] = old[3 - i][j];
                }
            }
            end();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            start();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    px[i][j] = old[i][3 - j];
                }
            }
            end();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            start();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    int k = 3 - i;
                    px[j][k] = old[i][j];
                }
            }
            end();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            start();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    int k = 3 - j;
                    px[k][i] = old[i][j];
                }
            }
            end();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void start()
        {
            old.Clear();
            for (int i = 0; i < px.Count; i++)
            {
                List<Color> c = new List<Color>();
                for (int j = 0; j < px[i].Count; j++)
                {
                    c.Add(px[i][j]);
                }
                old.Add(c);
            }
        }
        private void end()
        {
            Graphics pb1 = pictureBox1.CreateGraphics();
            for (int i = 0; i < px.Count; i++)
            {
                for (int j = 0; j < px[i].Count; j++)
                {
                    Brush brush = new SolidBrush(px[i][j]);
                    Rectangle rectangle = new Rectangle(i*40,j*40,40,40);
                    pb1.FillRectangle(brush, rectangle);
                }
            }
            Graphics pb2 = pictureBox2.CreateGraphics();
            for (int i = 0; i < old.Count; i++)
            {
                for (int j = 0; j < old[i].Count; j++)
                {
                    Brush brush = new SolidBrush(old[i][j]);
                    Rectangle rectangle = new Rectangle(i * 40, j * 40, 40, 40);
                    pb2.FillRectangle(brush, rectangle);
                }
            }
        }
    }
}