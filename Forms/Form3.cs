using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Runtime.Intrinsics.X86;

namespace WBGLXT
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

            label1.Text = "欢迎你，" + Form1.str1;
            string str1 = Form1.str1.Replace(" ", "");
            string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
            OleDbConnection conn = new OleDbConnection(Cstr);
            conn.Open();
            string Sstr = "SELECT Sid, WBid, Sphone from Staff where Sname = '" + str1 + "'";
            OleDbDataAdapter adap = new OleDbDataAdapter();
            DataSet ds = new DataSet();
            adap.SelectCommand = new OleDbCommand(Sstr, conn);
            adap.Fill(ds, "Staff");
            label5.Text = "门店编号：";
            label2.DataBindings.Add(new Binding("Text", ds, "Staff.WBid"));
            label6.Text = "职工编号：";
            label3.DataBindings.Add(new Binding("Text", ds, "Staff.Sid"));
            label7.Text = "联系电话：";
            label4.DataBindings.Add(new Binding("Text", ds, "Staff.Sphone"));
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 GKform = new Form2();
            this.Hide();
            GKform.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form2 GKform = new Form2();
            this.Hide();
            GKform.Show();
        }

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Staff f = new Staff();
            this.Hide();
            f.ShowDialog();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cpt cpt = new Cpt();
            this.Hide();
            cpt.ShowDialog();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            VIP vip = new VIP();
            this.Hide();
            vip.ShowDialog();
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Upcpt upcpt = new Upcpt();
            this.Hide();
            upcpt.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Downcpt downc = new Downcpt();
            this.Hide();
            downc.ShowDialog();
            
        }
    }
}
