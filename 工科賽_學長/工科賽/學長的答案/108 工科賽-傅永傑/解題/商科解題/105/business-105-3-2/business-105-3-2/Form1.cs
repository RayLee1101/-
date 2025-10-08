using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace business_105_3_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        class Node
        {
            public Node left = null;
            public Node right = null;
            public int data;

            public Node(int dd)
            {
                this.data = dd;
            }
        }
        StreamWriter sw = new StreamWriter(Directory.GetCurrentDirectory() + "/out.txt");
        string big = "";
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 2; i++)
            {
                StreamReader sr = new StreamReader(Directory.GetCurrentDirectory() + "/in" + i + ".txt");
                int n = Convert.ToInt32( sr.ReadLine());
                for (int j = 0; j < n; j++)
                {
                    int[] data = sr.ReadLine().Split(',').Select(x => Convert.ToInt32(x)).ToArray();
                    int[] data2 = sr.ReadLine().Split(',').Select(x => Convert.ToInt32(x)).ToArray();
                    PostTravel(CreateTree(data,data2));
                    big = big.Remove(big.Length - 1);
                    big += "\r\n";
                }
                big += "\r\n";
            }
            sw.Write(big);
            sw.Close();
        }
        int num = 0;
        private Node CreateTree(int[] data, int[] data2)
        {
            Node root = new Node(data2[0]);
            int index = Array.IndexOf(data, data2[0]);
            int[] left = data.Where((x, y) => y < index).ToArray();
            int[] right = data.Where((x, y) => y > index).ToArray();
            num = 0;
            CreateNode(left,right,ref root,data2);
            return root;
        }
        private void CreateNode(int[] left, int[] right,ref Node root,int[] map)
        {
            if (left.Length == 1)
            {
                num += 1;
                root.left = new Node(left[0]);
            }
            else if(left.Length > 1)
            {
                num += 1;
                int index = Array.IndexOf(left,map[num]);
                int[] l1 = left.Where((x, y) => y < index).ToArray();
                int[] r1 = left.Where((x, y) => y > index).ToArray();
                root.left = new Node(map[num]);
                CreateNode(l1,r1,ref root.left,map);
            }
            if (right.Length == 1)
            {
                num += 1;
                root.right = new Node(right[0]);
            }
            else if (right.Length > 1)
            {
                num += 1;
                int index = Array.IndexOf(right, map[num]);
                int[] l2 = right.Where((x, y) => y < index).ToArray();
                int[] r2 = right.Where((x, y) => y > index).ToArray();
                root.right = new Node(map[num]);
                CreateNode(l2, r2, ref root.right, map);
            }
        }
        private void PostTravel(Node root)
        {
            if (root != null)
            {
                PostTravel(root.left);
                PostTravel(root.right);
                big += root.data + ",";
            }
        }
    }
}
