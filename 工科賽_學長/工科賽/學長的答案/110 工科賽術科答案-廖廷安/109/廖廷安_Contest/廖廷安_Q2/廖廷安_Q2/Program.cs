using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Drawing;

namespace 廖廷安_Q2
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> lines = new List<string>();
            StreamReader reader = new StreamReader("./LabelData.txt");
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                lines.Add(line);
            }
            var datas = lines.Select(x =>
            {
                var arr = x.Split(' ');
                string fileName = arr[0];
                int count = Convert.ToInt32(arr[1]);
                List<List<string>> positions = new List<List<string>>();
                for (int i = 0; i < count; i++)
                {
                    int index = 2 + i * 4;
                    positions.Add(arr.Skip(index).Take(4).ToList());
                }
                return new
                {
                    fileName,
                    count,
                    positions
                };
            }).ToList();
            Console.WriteLine("開始繪製圖框！");
            datas.ForEach(x =>
            {
                Bitmap image = (Bitmap)Bitmap.FromFile("./" + x.fileName);
                Bitmap newBitmap = new Bitmap(image, image.Width, image.Height);
                Graphics graphics = Graphics.FromImage(newBitmap);
                Pen pen = new Pen(Color.Red, 1);
                x.positions.ForEach(y =>
                {
                    var startX = Convert.ToInt32(y[0]);
                    var startY = Convert.ToInt32(y[1]);
                    var endX = Convert.ToInt32(y[2]);
                    var endY = Convert.ToInt32(y[3]);
                    graphics.DrawRectangle(pen, new Rectangle(startX, startY, endX - startX, endY - startY));
                });
                newBitmap.Save("./imageOut/" + x.fileName);
                Console.WriteLine("在   ./" + x.fileName + "   圖檔中加框，以相同檔名入 imageOUT 中");
            });
            Console.WriteLine("繪製圖框結束");
        }
    }
}
