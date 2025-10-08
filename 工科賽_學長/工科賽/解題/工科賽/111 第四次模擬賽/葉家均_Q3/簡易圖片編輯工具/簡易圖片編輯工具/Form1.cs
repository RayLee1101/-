using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 簡易圖片編輯工具
{
    public partial class Form1 : Form
    {
        private Bitmap editBitmap = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void 開啓圖檔ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image file(*.jpg,*.jpeg,*.png)|*.jpg;*.jpeg;*.png";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                editBitmap = new Bitmap(Image.FromFile(openFileDialog.FileName));
                picBox.Image = editBitmap;
            }
        }

        private void 另存新檔ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Image file(*.jpg,*.jpeg,*.png)|*.jpg;*.jpeg;*.png";
            if(saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                editBitmap.Save(saveFileDialog.FileName);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            editBitmap.RotateFlip(RotateFlipType.Rotate270FlipNone);
            picBox.Image = editBitmap;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            editBitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
            picBox.Image = editBitmap;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            editBitmap.RotateFlip(RotateFlipType.RotateNoneFlipX);
            picBox.Image = editBitmap;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            editBitmap.RotateFlip(RotateFlipType.RotateNoneFlipY);
            picBox.Image = editBitmap;
        }
    }
}
