using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace _09_Q6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        class Order
        {
            public string people;
            public string phone;
            public DateTime dt;
            public Order(string people, string phone, DateTime dt)
            {
                this.people = people;
                this.phone = phone;
                this.dt = dt;
            }
        }
        List<Order> ans = new List<Order>();
        DateTime last = DateTime.Today;

        private void mc1_DateSelected(object sender, DateRangeEventArgs e)
        {
            if (last != mc1.SelectionStart)
            {
                ans.RemoveAll(x => x.dt.Equals(last));
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    string v1 = dgv.Rows[i].Cells[0].Value == null ? "" : dgv.Rows[i].Cells[0].Value.ToString();
                    string v2 = dgv.Rows[i].Cells[1].Value == null ? "" : dgv.Rows[i].Cells[1].Value.ToString();
                    if (v1 == "" || v2 == "")
                        continue;
                    Order or = new Order(v1, v2, last);
                    ans.Add(or);
                }
            }
            last = mc1.SelectionStart;
            try
            {
                dgv.Rows.Clear();
                dgv.AllowUserToAddRows = true;
                ans.Where(x => x.dt == mc1.SelectionStart).ToList().ForEach(x =>
                {
                    dgv.Rows.Add(new string[]
                {
                    x.people, x.phone
                });
                });
                if (dgv.Rows.Count > 5)
                    dgv.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                ans.Where(x => x.dt == mc1.SelectionStart).ToList().ForEach(x =>
                {
                    dgv.Rows.Add(new string[]
                {
                    x.people, x.phone
                });
                });
                if (dgv.Rows.Count > 5)
                    dgv.AllowUserToAddRows = false;
            }
        }

        private void dgv_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Rows.Count > 5)
                dgv.AllowUserToAddRows = false;
        }
    }
}
