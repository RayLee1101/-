using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.IO;

namespace _09_Q5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool isServer = false;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            isServer = checkBox1.Checked;
        }
        private TcpClient myClient;
        private TcpListener myListener;
        private void button1_Click(object sender, EventArgs e)
        {
            if (isServer)
            {
                BackgroundWorker bgwServer = new BackgroundWorker();
                bgwServer.DoWork += BgwServer_DoWork;
                bgwServer.RunWorkerAsync();
            }
            else
            {
                BackgroundWorker bgw = new BackgroundWorker();
                bgw.DoWork += Bgw_DoWork;
                bgw.RunWorkerAsync();
            }
        }

        private void BgwServer_DoWork(object sender, DoWorkEventArgs e)
        {
            myListener = new TcpListener(IPAddress.Parse(txtIP.Text), 13000);
            myListener.Start();
            txtCompa.Text = "等待客戶端連線中... \r\n";
            myListener.Start();
            myClient = myListener.AcceptTcpClient();
            txtCompa.Text += "連線成功! \r\n";
            NetworkStream ns = myClient.GetStream();
            while (true)
            {
                try
                {
                    byte[] numArray = new byte[256];
                    int n1 = ns.Read(numArray, 0, numArray.Length);
                    if (n1 == 0)
                        return;
                    string receive = "";
                    receive = Encoding.UTF8.GetString(numArray, 0, n1);
                    txtCompa.Text += receive + "\r\n";
                    txtCompa.Refresh();
                }
                catch (Exception ex)
                {
                    return;
                }
            }
        }

        private void Bgw_DoWork(object sender, DoWorkEventArgs e)
        {
            myClient = new TcpClient(txtIP.Text, 13000);
            NetworkStream ns = myClient.GetStream();
            while (true)
            {
                byte[] numArray = new byte[256];
                int n1 = ns.Read(numArray, 0, numArray.Length);
                if (n1 == 0)
                    return;
                string receive = "";
                receive = Encoding.UTF8.GetString(numArray, 0, n1);
                txtCompa.Text += receive + "\r\n";
                txtCompa.Refresh();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                NetworkStream ns = myClient.GetStream();
                ns.Write(Encoding.UTF8.GetBytes((isServer ? "S:" : "C:") + txtMessage.Text), 0, Encoding.UTF8.GetBytes((isServer ? "S:" : "C:") + txtMessage.Text).Length);
                txtCompa.Text += (isServer ? "S:" : "C:") + txtMessage.Text + "\r\n";
                txtMessage.Text = "";
            }
        }
    }
}
