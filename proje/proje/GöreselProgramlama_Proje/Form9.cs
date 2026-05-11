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
    public partial class Form9 : Form
    {
        public Form9()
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
        SqlCommand komut;
        SqlDataAdapter da;
        DataTable dt;


        void yenile()
        {
            try
            {
                komut=new SqlCommand("select * from Yazar",baglanti=sqlbaglanti.baglantiOn());
                //baglanti.Open();
                da = new SqlDataAdapter(komut);
                dt=new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource= dt;
                sqlbaglanti.baglantiOff(baglanti);
                
            }
            catch (Exception a)
            {
                sqlbaglanti.baglantiOff(baglanti);
                MessageBox.Show("Bir hata oluştu !!\nYazilimciniza bu mesaji iletiniz:\n"+ a);
            }
        }
        private void Form9_Load(object sender, EventArgs e)
        {
            //baglanti=new SqlConnection("server=BICER\\MSSQLSERVER1;initial catalog=KUTUPHANE;integrated security=SSPI");
            yenile();
            
        }

        private void Form9_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form2 anamenu=new Form2();
            anamenu.Show();
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString()+" " + dataGridView1.CurrentRow.Cells[2].Value.ToString();
            dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells[3].Value);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            YazarEkle frm = new YazarEkle();
            frm.ShowDialog();
            yenile();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            YazarEkle frm= new YazarEkle();
            frm.ID=Convert.ToInt32(textBox1.Text);
            frm.ShowDialog();
            yenile();
        }
    }
}
