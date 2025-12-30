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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace WBGLXT
{
    public partial class Upcpt : Form
    {
        string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
        OleDbConnection conn = new OleDbConnection();
        string strSql = "SELECT * from Cstm";
        OleDbDataAdapter adap = new OleDbDataAdapter();
        DataSet ds = new DataSet();
        public Upcpt()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            conn.Open();
            string strSql1 = "SELECT Area from Cstm WHERE Area = '" + textBox2.Text + "'";
            OleDbCommand cmd = new OleDbCommand(strSql, conn);
            OleDbDataReader dr = cmd.ExecuteReader();
            int flag = 0;
            while (dr.Read())
            {
                string s = dr[4].ToString().Replace(" ", "");
                if (s == textBox2.Text)
                {
                    MessageBox.Show("该位置已有人！");
                    flag = 1;
                    textBox2.Text = "";
                    textBox2.Focus();
                    break;
                }
            }
            dr.Close();
            if (flag == 0)
            {
                string strSql2 = "UPDATE Cstm SET Area = '" + textBox2.Text + "' WHERE id = '" + textBox1.Text + "'";
                OleDbCommand cmd1 = new OleDbCommand(strSql2, conn);
                int i = cmd1.ExecuteNonQuery();
                MessageBox.Show("上机成功!");
                textBox2.Text = "";
                textBox1.Text = "";
            }
            conn.Close();
        }
        private void Upcpt_Load(object sender, EventArgs e)
        {
            conn.ConnectionString = Cstr;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            conn.ConnectionString = Cstr;
            conn.Open();
            string strSql1 = "SELECT id from Cstm WHERE id = '" + textBox1.Text + "'";
            OleDbCommand cmd = new OleDbCommand(strSql, conn);
            OleDbDataReader dr = cmd.ExecuteReader();
            int flag = 0;
            while (dr.Read())
            {
                string s = dr[1].ToString().Replace(" ", "");
                if (s == textBox1.Text)
                {
                    MessageBox.Show("该用户已注册！");
                    flag = 1;
                    break;
                }
            }
            dr.Close();
            if (flag == 0)
            {
                MessageBox.Show("该用户尚未注册，请先注册！");
                Ins ins = new Ins();
                this.Hide();
                ins.ShowDialog();
            }
            conn.Close();
        }

        private void Upcpt_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }
    }
}
