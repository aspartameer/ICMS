using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using System.Data.OleDb;

namespace WBGLXT
{
    public partial class Query : Form
    {
        string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
        OleDbConnection conn = new OleDbConnection();
        string strSql = "SELECT * from Cstm";
        OleDbDataAdapter adap = new OleDbDataAdapter();
        DataSet ds = new DataSet();
        public Query()
        {
            InitializeComponent();
        }
        public static string str1;
        private void Query_Load(object sender, EventArgs e)
        {
            conn.ConnectionString = Cstr;
            updt();
            dataGridView1.DataSource = ds.Tables["Cstm"];
            dataGridView1.Columns[0].HeaderText = "姓名\n";
            dataGridView1.Columns[1].HeaderText = "身份证号\n";
            dataGridView1.Columns[2].HeaderText = "性别\n";
            dataGridView1.Columns[3].HeaderText = "电话号\n";
            dataGridView1.Columns[4].HeaderText = "座位号\n";
            dataGridView1.Columns[5].HeaderText = "是否是VIP\n";
            dataGridView1.Columns[6].HeaderText = "上网总时间\n";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (radioButton1.Checked == true && radioButton2.Checked == true)
            {
                MessageBox.Show("只能选择一种性别!");
                radioButton1.Checked = false;
                radioButton2.Checked = false;
            }
        }
        private void updt()
        {
            adap.SelectCommand = new OleDbCommand(strSql, conn);
            ds.Clear();
            adap.Fill(ds, "Cstm");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string strSql1 = "SELECT * from Cstm WHERE ";
            string s0 = "";
            string s1 = "";
            string s2 = "";
            string s3 = "";
            string s4 = "";
            string s5 = "";
            string s6 = "";
            string s7 = "";
            string s8 = "";
            if (radioButton1.Checked == true) { s0 = "Csex = '男' and "; }
            if (radioButton2.Checked == true) { s0 = "Csex = '女' and "; }
            if (textBox1.Text != "") { s1 = "Cname LIKE '%" + textBox1.Text + "%' and "; }
            if (textBox2.Text != "") { s2 = "id LIKE '%" + textBox2.Text + "%' and "; }
            if (textBox3.Text != "") { s3 = "Cphone LIKE '%" + textBox3.Text + "%' and "; }
            if (textBox4.Text != "") { s4 = "Area LIKE '%" + textBox4.Text + "%' and "; }
            if (textBox5.Text != "") { s5 = "Ttime LIKE '%" + textBox5.Text + "%' and "; }
            if (textBox6.Text != "") { s6 = "Isvip LIKE '%" + textBox6.Text + "%' and "; }
            if (s0 == s1 && s1 == s2 && s2 == s3 && s3 == s4 && s4 == s5 && s5 == s6 && s6 == "") { MessageBox.Show("请输入查询条件！"); }
            else
            {
                strSql1 = strSql1 + s0 + s1 + s2 + s3 + s4 + s5 + s6;
                int length = strSql1.Length - 4;
                strSql1 = strSql1.Substring(0, length);
                adap.SelectCommand = new OleDbCommand(strSql1, conn);
                ds.Clear();
                adap.Fill(ds, "Cstm");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Query_Load(sender, e);
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }

        private void Query_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }
    }
}
