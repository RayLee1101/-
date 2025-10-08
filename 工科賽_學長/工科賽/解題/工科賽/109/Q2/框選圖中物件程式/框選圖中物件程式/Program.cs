using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Drawing;

namespace 框選圖中物件程式
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("開始繪製圖框！");
            Directory.CreateDirectory("imageOUT");

            var dataList = new StreamReader("./LabelData.txt").ReadToEnd().Split('\n').ToList();
            dataList.ForEach(x =>
            {
                var splitData = x.Split(' ').ToList();
                var fileName = splitData[0];
                var bitmap = (Bitmap)Image.FromFile("./" + fileName);
                var drawBitmap = new Bitmap(bitmap.Width, bitmap.Height);
                var graphic = Graphics.FromImage(drawBitmap);
                var pen = new Pen(Color.Red, 3);

                graphic.DrawImage(bitmap, 0,0, bitmap.Width, bitmap.Height);

                for (int i = 2; i < splitData.Count; i += 4)
                {
                    var firstX = splitData[i].toInt();
                    var firstY = splitData[i + 1].toInt();
                    var secondX = splitData[i + 2].toInt();
                    var secondY = splitData[i + 3].toInt();

                    var linePoints = new List<Point>()
                    {
                        new Point(firstX, firstY),
                        new Point(secondX, firstY),
                        new Point(secondX, secondY),
                        new Point(firstX, secondY),
                        new Point(firstX, firstY)
                    };

                    graphic.DrawLines(pen, linePoints.ToArray());
                }

                graphic.Save();

                drawBitmap.Save("./imageOUT/" + fileName);

                graphic.Dispose();
                bitmap.Dispose();
                drawBitmap.Dispose();

                Console.WriteLine($"在  ./{fileName}  圖檔中加框，以相同檔名存入 imageOUT 中");
            });

            Console.WriteLine("繪製圖框結束！");
            Console.ReadKey();

        }
    }

    static class Extension
    {
        public static int toInt(this string str)
        {
            return Convert.ToInt32(str);
        }
    }
}
