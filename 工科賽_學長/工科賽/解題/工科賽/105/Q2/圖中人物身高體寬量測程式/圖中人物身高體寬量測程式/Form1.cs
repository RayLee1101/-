using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 圖中人物身高體寬量測程式
{
    public partial class Form1 : Form
    {
        double basicMaxHeight, manMaxHeight, basicMaxWidth, manMaxWidth, basicMinHeight, basicMinWidth, manMinHeight, manMinWidth;

        private void btnWidth_Click(object sender, EventArgs e)
        {
            double value = 830 / (basicMaxHeight - basicMinHeight);
            txtWidth.Text = (value * (manMaxWidth- manMinWidth)).ToString();
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files(*.jpg)|*.jpg";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var image = Image.FromFile(openFileDialog.FileName);
                picBox.Image = image;

                var bitmap = new Bitmap(image);
                basicMaxHeight = 0;
                basicMaxWidth = 0;
                basicMinHeight = bitmap.Height;
                basicMinWidth = bitmap.Width;
                manMaxHeight = 0;
                manMaxWidth = 0;
                manMinHeight = bitmap.Height;
                manMinWidth = bitmap.Width;
                var mode = 0;

                for (int i = 0; i < bitmap.Width; i++)
                {
                    var times = 0;
                    for (int j = 0; j < bitmap.Height; j++)
                    {
                        var pixel = bitmap.GetPixel(i, j);
                        var colorValue = pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11;
                        if (colorValue > 200)
                        {
                            times += 1;
                            if (times == bitmap.Height - 1 && i > basicMaxWidth && basicMaxWidth != 0)
                            {
                                mode = 1;
                            }
                            continue;
                        }

                        if (mode == 0)
                        {
                            basicMaxHeight = Math.Max(basicMaxHeight, j);
                            basicMaxWidth = Math.Max(basicMaxWidth, i);
                            basicMinHeight = Math.Min(basicMinHeight, j);
                            basicMinWidth = Math.Min(basicMinWidth, i);
                        }
                        else
                        {
                            manMaxHeight = Math.Max(manMaxHeight, j);
                            manMaxWidth = Math.Max(manMaxWidth, i);
                            manMinHeight = Math.Min(manMinHeight, j);
                            manMinWidth = Math.Min(manMinWidth, i);
                        }
                    }
                }

                txtHeight.Text = "";
                txtWidth.Text = "";
                btnHeight.Enabled = btnWidth.Enabled = txtHeight.Enabled = txtWidth.Enabled = true;
            }
        }

        private void btnHeight_Click(object sender, EventArgs e)
        {
            double value = 830 / (basicMaxHeight - basicMinHeight);
            txtHeight.Text = (value * (manMaxHeight - manMinHeight)).ToString();
        }
    }
}
