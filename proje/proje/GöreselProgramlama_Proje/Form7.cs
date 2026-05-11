using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace GöreselProgramlama_Proje
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            formsurukle(this);
        }
        bool harakte = false;
        int farex, farey;
        void formsurukle(Form frm)
        {
            frm.MouseUp += (sender, e) =>
            {
                harakte = false;

            };
            frm.MouseMove += (sender, e) =>
            {
                if (harakte)
                {
                    this.SetDesktopLocation(MousePosition.X - farex, MousePosition.Y - farey);

                }
            };

            frm.MouseDown += (sender, e) =>
            {
                if (e.Y <= 50)
                {
                    harakte = true;
                    farex = e.X;
                    farey = e.Y;
                }
            };

        }

        SqlConnection baglanti; sqlbaglanti sqlbaglanti=new sqlbaglanti();
        SqlDataAdapter da;
        SqlCommand komut;
        SqlDataReader dr;

        void yenile()
        {
            try
            {
                komut = new SqlCommand("select * from Kategori", baglanti=sqlbaglanti.baglantiOn());
                //baglanti.Open();
                da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                sqlbaglanti.baglantiOff(baglanti);
            }
            catch (Exception a)
            {
                MessageBox.Show("Bir hata oluştu !!!\nYazalimciniza bu kodu iletiniz:\n"+a);
                sqlbaglanti.baglantiOff(baglanti);
            }
          

        }
        private void Form7_Load(object sender, EventArgs e)
        {
            baglanti=new SqlConnection("server=BICER\\MSSQLSERVER1; initial catalog=KUTUPHANE;integrated security=SSPI");
            yenile();

        }

        private void Form7_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form2 anamenu = new Form2();
            anamenu.Show();
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form8 frm = new Form8();
            frm.ShowDialog();
            yenile();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form8 frm = new Form8();
            frm.ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            yenile();
        }
    }
}
