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
    public partial class Form8 : Form
    {
        public Form8()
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
        SqlDataReader dr;
        public int ID = 0;
        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                komut = new SqlCommand("Update Kategori set KategoriAdi=@a1 where KategoriID="+ID, baglanti=sqlbaglanti.baglantiOn());
                komut.Parameters.AddWithValue("@a1", textBox2.Text);
                //baglanti.Open();
                komut.ExecuteNonQuery();
                sqlbaglanti.baglantiOff(baglanti);

            }
            catch (Exception a)
            {
                MessageBox.Show("Bir hata oluştu !!\nYazilimciniza bu hatayi bildirin:\n" + a);
                sqlbaglanti.baglantiOff(baglanti);
            }
            this.Close();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            if (ID!=0)
            {
                button1.Visible = false;
                button3.Visible = true;

            }
            else
            {
                button1.Visible = true;
                button3.Visible = false;

            }
            //baglanti = new SqlConnection("server=BICER\\MSSQLSERVER1;Initial Catalog=KUTUPHANE;Integrated Security=SSPI");
            try
            {
                if (ID != 0)
                {
                    komut = new SqlCommand("select * from Kategori where KategoriID=" + ID, baglanti=sqlbaglanti.baglantiOn());
                    //baglanti.Open();
                    dr = komut.ExecuteReader();
                    if (dr.Read())
                    {
                        textBox2.Text = dr.GetValue(1).ToString();
                    }
                    sqlbaglanti.baglantiOff(baglanti);
                }
            }
            catch (Exception a)
            {
                MessageBox.Show("Bir hata oluştu !!\nYazilimciniza bu hatayi bildirin:\n" + a);
                sqlbaglanti.baglantiOff(baglanti);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 frm = new Form2();
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                komut = new SqlCommand("insert into Kategori values (@a1)", baglanti=sqlbaglanti.baglantiOn());
                komut.Parameters.AddWithValue("@a1", textBox2.Text);
                //baglanti.Open();
                komut.ExecuteNonQuery();
                sqlbaglanti.baglantiOff(baglanti);

            }
            catch (Exception a)
            {
                MessageBox.Show("Bir hata oluştu !!\nYazilimciniza bu hatayi bildirin:\n" + a);
                sqlbaglanti.baglantiOff(baglanti);
            }
            this.Close();
        }
    }
}
