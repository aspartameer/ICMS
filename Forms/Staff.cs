using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WBGLXT
{
    public partial class Staff : Form
    {
        string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
        OleDbConnection conn = new OleDbConnection();
        string strSql = "SELECT * from Staff";
        OleDbDataAdapter adap = new OleDbDataAdapter();
        DataSet ds = new DataSet();
        public Staff()
        {
            InitializeComponent();
        }

        private void Staff_Load(object sender, EventArgs e)
        {
            conn.ConnectionString = Cstr;
            updt();
            dataGridView1.DataSource = ds.Tables["Staff"];
            dataGridView1.Columns[0].HeaderText = "姓名\n";
            dataGridView1.Columns[1].HeaderText = "门店编号\n";
            dataGridView1.Columns[2].HeaderText = "职工编号\n";
            dataGridView1.Columns[3].HeaderText = "性别\n";
            dataGridView1.Columns[4].HeaderText = "住址\n";
            dataGridView1.Columns[5].HeaderText = "电话号\n";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void updt()
        {
            adap.SelectCommand = new OleDbCommand(strSql, conn);
            ds.Clear();
            adap.Fill(ds, "Staff");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要删除该工作人员信息吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            { return; }
            dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
        }

        private void button2_Click(object sender, EventArgs e)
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
            catch { MessageBox.Show("更新失败！"); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Staff_Load(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }

        private void Staff_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }
    }
}

