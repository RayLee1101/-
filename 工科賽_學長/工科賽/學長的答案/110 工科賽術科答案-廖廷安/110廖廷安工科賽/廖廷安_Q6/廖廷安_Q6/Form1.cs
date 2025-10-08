using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 廖廷安_Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<Car> cars = new List<Car>();
            for (int i = 0; i < textBox1.Lines.Length; i++)
            {
                string line = textBox1.Lines[i];
                var split = line.Split(' ').Select(x => Convert.ToInt32(x)).ToList();
                cars.Add(new Car()
                {
                    In = split[0],
                    Out = split[1],
                    Index = i
                });
            }

            int carCount = 0;
            cars = cars.OrderBy(x => x.In).ToList();
            List<Car> stack = new List<Car>();
            int max = cars.Max(x => x.Out);
            int min = cars.Min(x => x.In);
            List<Car> history = new List<Car>();
            for (int i = min; i <= max; i++)
            {
                var cs = cars.Where(x => x.In == i && x.Out >= i).Except(stack).OrderBy(x => x.Index).ToList();
                cs.ForEach(x =>
                {
                    if (stack.Count == 0)
                    {
                        stack.Add(x);
                        carCount += 1;
                        history.Add(x);
                    } else if (!stack.Any(y => (Enumerable.Range(y.In, y.Out - y.In).Intersect(Enumerable.Range(x.In, x.Out - x.In)).Count() != 0 && Enumerable.Range(y.In, y.Out - y.In).Intersect(Enumerable.Range(x.In, x.Out - x.In)).Count() != x.Out - x.In)))
                    {
                        stack.Add(x);
                        carCount += 1;
                        history.Add(x);
                    }
                });
                if(stack.Count > 0)
                {
                    stack = stack.Where(x => x.In <= i && x.Out >= i).ToList();
                }
            }
            textBox2.Text = carCount.ToString();
        }
    }

    public class Car
    {
        public int In { get; set; }
        public int Out { get; set; }
        public int Index { get; set; }
    }
}
