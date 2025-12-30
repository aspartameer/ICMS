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
    public partial class VIP : Form
    {
        string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
        OleDbConnection conn = new OleDbConnection();
        string strSql = "SELECT * from Vip";
        OleDbDataAdapter adap = new OleDbDataAdapter();
        DataSet ds = new DataSet();
        public VIP()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要删除该VIP吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            { return; }
            dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);

        }
        private void updt()
        {
            adap.SelectCommand = new OleDbCommand(strSql, conn);
            ds.Clear();
            adap.Fill(ds, "Vip");
        }
        private void VIP_Load(object sender, EventArgs e)
        {
            conn.ConnectionString = Cstr;
            updt();
            dataGridView1.DataSource = ds.Tables["Vip"];
            dataGridView1.Columns[0].HeaderText = "姓名\n";
            dataGridView1.Columns[1].HeaderText = "身份证号\n";
            dataGridView1.Columns[2].HeaderText = "VIP等级\n";
            dataGridView1.Columns[3].HeaderText = "余额\n";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定保存所作修改吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            { return; }
            OleDbCommandBuilder cb = new OleDbCommandBuilder();
            cb.DataAdapter = adap;
            try
            {
                adap.Update(ds.Tables["Vip"]);
                ds.AcceptChanges();
            }
            catch { MessageBox.Show("保存失败！"); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            VIP_Load(sender, e);
            textBox1.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("请输入查询条件！");
                textBox1.Focus();
                return;
            }
            string Id = textBox1.Text;
            string strSql = "SELECT * from Vip WHERE Id LIKE '%" + Id + "%'";
            exeSql(strSql);
        }
        private void exeSql(String strSql)
        {
            adap.SelectCommand = new OleDbCommand(strSql, conn);
            ds.Clear();
            adap.Fill(ds, "Vip");
        }

        private void VIP_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }
    }
}
