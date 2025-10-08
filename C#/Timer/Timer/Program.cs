using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Timers
{
    internal class Program
    {
        public static int Time = 1;
        static void Main()
        {
            //Timer timer = new Timer(1000); // 1000 毫秒 = 1 秒
            //timer.Elapsed += OnTimedEvent;
            //timer.AutoReset = true; // 設定為 true，表示定時器會一直執行

            //timer.Start(); // 開始定時器

            //Console.WriteLine("按下任意鍵停止定時器...");
            //Console.ReadKey();

            //timer.Stop(); // 停止定時器
            Timer timer = new Timer(500);
            timer.Elapsed += Time_Console;
            timer.Start();

            Console.WriteLine("按下停止");
            Console.ReadKey();
            
            timer.Stop();
        }

        private static void OnTimedEvent(object sender, ElapsedEventArgs e)
        {
            Console.WriteLine("定時事件觸發於 {0}", e.SignalTime);
        }

        public static void Time_Console(object sender, ElapsedEventArgs e)
        {
            Console.WriteLine(Time);
            Time++;
        }
    }
}
