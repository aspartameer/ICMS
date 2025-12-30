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
using System.Drawing.Text;
using System.Data.Common;


namespace WBGLXT
{
    public partial class Form2 : Form
    {
        string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
        OleDbConnection conn = new OleDbConnection();
        string strSql = "SELECT * from Cstm";
        OleDbDataAdapter adap = new OleDbDataAdapter();
        DataSet ds = new DataSet();
        BindingManagerBase bind;
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

            conn.ConnectionString = Cstr;
            adap.SelectCommand = new OleDbCommand(strSql, conn);
            adap.Fill(ds, "Cstm");
            textBox1.DataBindings.Add(new Binding("Text", ds, "Cstm.Cname"));
            textBox2.DataBindings.Add(new Binding("Text", ds, "Cstm.id"));
            textBox3.DataBindings.Add(new Binding("Text", ds, "Cstm.Csex"));
            textBox4.DataBindings.Add(new Binding("Text", ds, "Cstm.Cphone"));
            textBox5.DataBindings.Add(new Binding("Text", ds, "Cstm.Area"));
            textBox6.DataBindings.Add(new Binding("Text", ds, "Cstm.Isvip"));
            textBox7.DataBindings.Add(new Binding("Text", ds, "Cstm.Ttime"));
            bind = this.BindingContext[ds, "Cstm"];
            getpage();
        }
        private void getpage()
        {
            label8.Text = (bind.Position + 1) + "/" + bind.Count;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bind.Position = 0;
            getpage();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bind.Position -= 1;
            getpage();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bind.Position += 1;
            getpage();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bind.Position = bind.Count - 1;
            getpage();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form3 DHForm = new Form3();
            this.Hide();
            DHForm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Query Qform = new Query();
            this.Hide();
            Qform.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Ins form = new Ins();
            this.Hide();
            form.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Updt f = new Updt();
            this.Hide();
            f.ShowDialog();

        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.Show();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
    }
}
