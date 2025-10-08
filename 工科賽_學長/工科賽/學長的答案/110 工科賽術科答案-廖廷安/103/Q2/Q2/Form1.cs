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

namespace Q2
{
    public partial class Form1 : Form
    {
        List<Person> people;
        double uH, uW, oH, oW;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            people = new List<Person>();
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                FileStream fileStream = new FileStream(dialog.FileName, FileMode.Open);
                StreamReader reader = new StreamReader(fileStream);
                string line = reader.ReadLine();
                line = reader.ReadLine();
                while (line != null)
                {
                    var split = line.Split(' ').Select(x => Convert.ToDouble(x)).ToList();
                    people.Add(new Person()
                    {
                        Index = people.Count,
                        Weight = split[0],
                        Height = split[1]
                    });
                    line = reader.ReadLine();
                }
                reader.Dispose();
                fileStream.Close();
            }
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            people.ForEach(x =>
            {
                textBox1.Text += x.Index.ToString().PadLeft(2, ' ') + "                " + x.Weight + "                " + x.Height + "\r\n";
            });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            uH = people.Select(x => x.Height).Average();
            uW = people.Select(x => x.Weight).Average();
            oH = people.Select(x => Math.Pow(x.Height - uH, 2)).Average();
            oW = people.Select(x => Math.Pow(x.Weight - uW, 2)).Average();
            Random random = new Random(Guid.NewGuid().GetHashCode());
            int[] indexs = new int[3];
            while(indexs.Select((x, index) => indexs.ToList().IndexOf(x) != index).Any(x => x))
            {
                for (int i = 0; i < 3; i++)
                {
                    indexs[i] = random.Next(0, people.Count);
                }
            }
            Person[] avgPeo = indexs.Select(x => people[x]).ToArray();
            for (int i = 0; i < 200; i++)
            {
                for (int j = 0; j < people.Count; j++)
                {
                    double[] ds = { 0, 0, 0 };
                    Person person = people[j];
                    for (int k = 0; k < 3; k++)
                    {
                        ds[k] = Math.Sqrt(Math.Pow(person.Weight - avgPeo[k].Weight, 2) + Math.Pow(person.Height - avgPeo[k].Height, 2));
                    }
                    double min = ds.Min();
                    person.Group = ds.ToList().IndexOf(min);
                }
                avgPeo = new Person[3];
                for (int j = 0; j < 3; j++)
                {
                    var list = people.Where(x => x.Group == j).ToList();
                    avgPeo[j] = new Person()
                    {
                        Weight = list.Select(x => x.Weight).Average(),
                        Height = list.Select(x => x.Height).Average()
                    };
                }
            }
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            people.ForEach(x =>
            {
                textBox2.Text += $"第{x.Index}筆屬於{x.Group}堆\r\n";
            });
            people.Where(x => x.Group == 0).ToList().ForEach(x =>
            {
                textBox3.Text += x.Index.ToString().PadLeft(2, ' ') + "                " + x.Weight + "                " + x.Height + "\r\n";
            });
            people.Where(x => x.Group == 1).ToList().ForEach(x =>
            {
                textBox4.Text += x.Index.ToString().PadLeft(2, ' ') + "                " + x.Weight + "                " + x.Height + "\r\n";
            });
            people.Where(x => x.Group == 2).ToList().ForEach(x =>
            {
                textBox5.Text += x.Index.ToString().PadLeft(2, ' ') + "                " + x.Weight + "                " + x.Height + "\r\n";
            });
            Console.WriteLine("a");
        }
    }

    public class Person
    {
        public double Weight { get; set; }
        public double Height { get; set; }
        public int Index { get; set; }
        public int Group { get; set; }
    }
}
