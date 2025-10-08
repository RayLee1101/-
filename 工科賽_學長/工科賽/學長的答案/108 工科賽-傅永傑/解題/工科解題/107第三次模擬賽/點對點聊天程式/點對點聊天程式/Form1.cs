using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;

namespace 點對點聊天程式
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool IsServer = false;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            IsServer = checkBox1.Checked;
        }
        private TcpClient client;
        private TcpListener listener;
        private void button1_Click(object sender, EventArgs e)
        {
            txtMessage.Enabled = true;
            if (IsServer)
            {
                BackgroundWorker BgwServer = new BackgroundWorker();
                BgwServer.DoWork += BgwServer_DoWork;
                BgwServer.RunWorkerAsync();
            }
            else
            {
                BackgroundWorker BgwClient = new BackgroundWorker();
                BgwClient.DoWork += BgwClient_DoWork;
                BgwClient.RunWorkerAsync();
            }
        }

        private void BgwClient_DoWork(object sender, DoWorkEventArgs e)
        {
            client = new TcpClient(txtIP.Text, 13000);
            txtChat.Text += "連線成功\r\n";
            NetworkStream stream = client.GetStream();
            while (true)
            {
                try
                {
                    byte[] numArray = new byte[256];
                    int n1 = stream.Read(numArray, 0, numArray.Length);
                    if (n1 == 0)
                        return;
                    string receive = "";
                    receive = Encoding.UTF8.GetString(numArray, 0, n1);
                    txtChat.Text += receive + "\r\n";
                    txtChat.Refresh();
                }
                catch (Exception ex)
                {
                    return;
                }
            }
        }

        private void BgwServer_DoWork(object sender, DoWorkEventArgs e)
        {
            listener = new TcpListener(IPAddress.Parse(txtIP.Text), 13000);
            listener.Start();
            txtChat.Text = "啟動成功，等待連線...\r\n";
            client = listener.AcceptTcpClient();
            txtChat.Text += "來自127.0.0.1的連線，已完成\r\n";
            NetworkStream stream = client.GetStream();
            while (true)
            {
                try
                {
                    byte[] numArray = new byte[256];
                    int n1 = stream.Read(numArray, 0, numArray.Length);
                    if (n1 == 0)
                        return;
                    string receive = "";
                    receive = Encoding.UTF8.GetString(numArray, 0, n1);
                    txtChat.Text += receive + "\r\n";
                    txtChat.Refresh();
                }
                catch (Exception ex)
                {
                    return;
                }
            }
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                NetworkStream stream = client.GetStream();
                stream.Write(Encoding.UTF8.GetBytes((IsServer ? "S:" : "C:") + txtMessage.Text), 0, Encoding.UTF8.GetBytes((IsServer ? "S:" : "C:") + txtMessage.Text).Length);
                txtChat.Text += ((IsServer ? "S:" : "C:") + txtMessage.Text) + "\r\n";
                txtMessage.Text = "";
            }
        }
    }
}
