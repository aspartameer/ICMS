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
using System.Xml.Linq;

namespace WBGLXT
{

    public partial class Ins : Form
    {
        public Ins()
        {
            InitializeComponent();
        }

        private void Ins_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
            OleDbConnection conn = new OleDbConnection(Cstr);
            string Sstr2 = "INSERT INTO Usr (WBid, Id) VALUES ('" + Form1.str2 + "', '" + textBox2.Text + "')";
            string Sstr = "INSERT INTO Cstm (Cname, id, Csex, Cphone, Isvip) VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "', 'n')";
            conn.Open();
            OleDbCommand cmd = new OleDbCommand(Sstr, conn);
            OleDbCommand cmd2 = new OleDbCommand(Sstr2, conn);
            try
            {
                int i = cmd.ExecuteNonQuery();
                int j = cmd2.ExecuteNonQuery();
                MessageBox.Show("成功添加！");
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox1.Focus();
            }
            catch
            {
                MessageBox.Show("添加失败！(身份证号唯一！）");
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox1.Focus();
            }
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 oldf = new Form2();
            this.Hide();
            oldf.Show();
        }

        private void Ins_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form2 oldf1 = new Form2();
            this.Hide();
            oldf1.Show();
        }
    }
}
