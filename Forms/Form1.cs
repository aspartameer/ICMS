using System.Data;
using System.Data.OleDb;


namespace WBGLXT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public static string str1,str2;

        private void button1_Click(object sender, EventArgs e)
        {
            string Cstr = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = WBGLXT.accdb";
            OleDbConnection conn = new OleDbConnection(Cstr);
            string Sstr = "SELECT Count (*) from Admin where Sid = '" + textBox1.Text + "' And Spsw = '" + textBox2.Text + "'";
            conn.Open();
            OleDbCommand cmd = new OleDbCommand(Sstr, conn);
            int i = (int)cmd.ExecuteScalar();
            if (i > 0)
            {
                string Sstr1 = "SELECT Sname from Staff where Sid = '" + textBox1.Text + "'";
                OleDbDataAdapter adap = new OleDbDataAdapter();
                DataSet ds = new DataSet();
                adap.SelectCommand = new OleDbCommand(Sstr1, conn);
                adap.Fill(ds, "Staff");
                label4.DataBindings.Add(new Binding("Text", ds, "Staff.Sname"));
                str1 = label4.Text;
                str2 = textBox3.Text;
                MessageBox.Show("µÇÂ¼³É¹¦£¡");
                this.Hide();
                Form3 DHForm = new Form3();
                conn.Close();
                DHForm.Show();
            }
            else
            {
                MessageBox.Show("µÇÂ¼Ê§°Ü£¬ÇëÖØÊÔ£¡");
                conn.Close();
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox3.Focus();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label4.Visible = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
