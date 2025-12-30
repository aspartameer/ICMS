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
using static System.ComponentModel.Design.ObjectSelectorEditor;


namespace WBGLXT
{
    public partial class Downcpt : Form
    {
        string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
        OleDbConnection conn = new OleDbConnection();
        
        public Downcpt()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string strSql2 = "UPDATE Cstm SET Ttime = Ttime + " + int.Parse(textBox2.Text) + ", Area = '" + "'" + " WHERE Area = '" + textBox1.Text + "'";
            string strSql3 = "SELECT * from Cstm WHERE Area = '" + textBox1.Text + "'";
            conn.Open();
            OleDbCommand cmd3 = new OleDbCommand(strSql3, conn);
            OleDbDataReader dr = cmd3.ExecuteReader();
            while (dr.Read())
            {
                string s = dr[4].ToString().Replace(" ", "");
                if (s == textBox1.Text) { label4.Text = dr[1].ToString().Replace(" ", ""); }
            }
            dr.Close();
            string time = DateTime.Now.ToString();
            string strSql4 = "INSERT INTO SW (SWno,id, Area, Sigtime) VALUES (#" + time + "#, '" + label4.Text + "', '" + textBox1.Text + "', " + textBox2.Text + ")";
            try
            {

                OleDbCommand cmd2 = new OleDbCommand(strSql2, conn);
                int j = cmd2.ExecuteNonQuery();
                OleDbCommand cmd4 = new OleDbCommand(strSql4, conn);
                int i = cmd4.ExecuteNonQuery();
                MessageBox.Show("已完成下机！");
                textBox1.Text = "";
                textBox2.Text = "";
                conn.Close();
            }
            catch 
            {
                MessageBox.Show("该位置无人！请重新输入！");
                textBox1.Text = "";
                textBox2.Text = "";
                conn.Close();
            }
        }

        private void Downcpt_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void Downcpt_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }

        private void Downcpt_Load(object sender, EventArgs e)
        {
            label4.Visible = false;
            conn.ConnectionString = Cstr;
        }
    }
}
