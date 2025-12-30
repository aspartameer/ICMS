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
using System.Data.OleDb;
namespace WBGLXT
{
    public partial class Updt : Form
    {
        string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
        OleDbConnection conn = new OleDbConnection();
        string strSql = "SELECT * from Cstm";
        OleDbDataAdapter adap = new OleDbDataAdapter();
        DataSet ds = new DataSet();
        public Updt()
        {
            InitializeComponent();
        }

        private void Updt_Load(object sender, EventArgs e)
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
        }
        private void updt()
        {
            adap.SelectCommand = new OleDbCommand(strSql, conn);
            ds.Clear();
            adap.Fill(ds, "Cstm");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要删除该顾客信息吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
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
                adap.Update(ds.Tables["Cstm"]);
                ds.AcceptChanges();
            }
            catch { MessageBox.Show("更新失败！"); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Updt_Load(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            this.Hide();
            form.Show();

        }

        private void Updt_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }
    }
}
