using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using System.Text;

namespace Q2
{
    public partial class Form1 : Form
    {
        private List<String> soundexList = new List<string>()
        {
            "",
            "BPFV",
            "CSKGIQXZ",
            "DT",
            "L",
            "MN",
            "R"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private int getCode(char c)
        {
            return soundexList.FindIndex(x => x.Contains(c));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var soundexResult = new List<String>();
            txtName.Lines.ToList().ForEach(name =>
            {
                var first = name.First();
                var line = "";
                var before = getCode(first).ToString();
                name.Substring(1, name.Length - 1).ToList().ForEach(x=>
                {
                    if("AEIOUYWH".ToList().Contains(x))
                    {
                        before = "";
                        return;
                    }

                    var index = getCode(x).ToString();
                    if (before == index)
                        return;

                    before = index;
                    line += before;
                });

                soundexResult.Add((first+ line.PadRight(3, '0')).ToString().Substring(0,4));
            });

            txtSoundex.Text = String.Join("\r\n", soundexResult);
        }
    }
}
