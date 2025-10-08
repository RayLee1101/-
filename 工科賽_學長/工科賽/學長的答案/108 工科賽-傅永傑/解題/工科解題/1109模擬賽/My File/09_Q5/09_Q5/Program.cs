using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _09_Q5
{
    static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            A:
            try
            {
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                goto A;
            }
            
        }
    }
}
