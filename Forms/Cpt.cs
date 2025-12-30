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

namespace WBGLXT
{
    public partial class Cpt : Form
    {
        string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
        OleDbConnection conn = new OleDbConnection();
        string strSql = "SELECT * from Cpt";
        OleDbDataAdapter adap = new OleDbDataAdapter();
        DataSet ds = new DataSet();
        public Cpt()
        {
            InitializeComponent();
        }

        private void Cpt_Load(object sender, EventArgs e)
        {
            conn.ConnectionString = Cstr;
            updt();
            dataGridView1.DataSource = ds.Tables["Cpt"];
            dataGridView1.Columns[0].HeaderText = "座位号\n";
            dataGridView1.Columns[1].HeaderText = "配置\n";
            dataGridView1.Columns[2].HeaderText = "价格\n";
            dataGridView1.Columns[3].HeaderText = "是否有人\n";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void updt()
        {
            adap.SelectCommand = new OleDbCommand(strSql, conn);
            ds.Clear();
            adap.Fill(ds, "Cpt");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要删除该机器信息吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            { return; }
            dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定保存所作修改吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            { return; }
            OleDbCommandBuilder cb = new OleDbCommandBuilder();
            cb.DataAdapter = adap;
            try
            {
                adap.Update(ds.Tables["Staff"]);
                ds.AcceptChanges();
            }
            catch { MessageBox.Show("保存失败！"); }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Cpt_Load(sender, e);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }


        private void exeSql(String strSql)
        {
            adap.SelectCommand = new OleDbCommand(strSql, conn);
            ds.Clear();
            adap.Fill(ds, "Cpt");
        }


        private void button7_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                string strSql = "SELECT * from Cpt WHERE Isbusy = 'y' AND Area LIKE 'A%'";
                exeSql(strSql);
            }
            else if (radioButton2.Checked)
            {
                string strSql = "SELECT * from Cpt WHERE Isbusy = 'n' AND Area LIKE 'A%'";
                exeSql(strSql);
            }
            else
            {
                string strSql = "SELECT * from Cpt WHERE Area LIKE 'A%'";
                exeSql(strSql);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                string strSql = "SELECT * from Cpt WHERE Isbusy = 'y' AND Area LIKE 'B%'";
                exeSql(strSql);
            }
            else if (radioButton2.Checked)
            {
                string strSql = "SELECT * from Cpt WHERE Isbusy = 'n' AND Area LIKE 'B%'";
                exeSql(strSql);
            }
            else
            {
                string strSql = "SELECT * from Cpt WHERE Area LIKE 'B%'";
                exeSql(strSql);
            }

        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                string strSql = "SELECT * from Cpt WHERE Isbusy = 'y' AND Area LIKE 'C%'";
                exeSql(strSql);
            }
            else if (radioButton2.Checked)
            {
                string strSql = "SELECT * from Cpt WHERE Isbusy = 'n' AND Area LIKE 'C%'";
                exeSql(strSql);
            }
            else
            {
                string strSql = "SELECT * from Cpt WHERE Area LIKE 'C%'";
                exeSql(strSql);
            }
        }

        private void Cpt_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }
    }
}
