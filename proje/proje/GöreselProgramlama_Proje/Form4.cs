using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GöreselProgramlama_Proje
{
    public partial class Form4 : Form
    {
        public Form4()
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
        SqlDataAdapter da;
        public string btntext = "",ID="";
        private void Form4_Load(object sender, EventArgs e)
        {
            //baglanti = new SqlConnection("server=BICER\\MSSQLSERVER1;Initial Catalog=KUTUPHANE;Integrated Security=SSPI");
            komut = new SqlCommand("select * from Yazar",baglanti=sqlbaglanti.baglantiOn());
            //baglanti.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr.GetValue(1)+" "+dr.GetValue(2));
            }
            sqlbaglanti.baglantiOff(baglanti);
            komut = new SqlCommand("select * from Kategori", baglanti=sqlbaglanti.baglantiOn());
            //baglanti.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBox2.Items.Add(dr.GetValue(1));
            }
            sqlbaglanti.baglantiOff(baglanti);
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;



            sqlbaglanti.baglantiOff(baglanti);
            if (btntext == "Ekle")
            {
                button3.Visible= false;
                button2.Visible = true;

            }
            else
            {
                button2.Visible = false;
                button3.Visible = true;
                komut = new SqlCommand("select * from Kitap where KitapID=@a1", baglanti=sqlbaglanti.baglantiOn());
                komut.Parameters.AddWithValue("@a1", ID);
                //baglanti.Open();
                dr = komut.ExecuteReader();
                dr.Read();
                textBox1.Text = dr.GetValue(1).ToString();
                comboBox1.SelectedIndex = Convert.ToInt32(dr.GetValue(2)) - 1;
                comboBox2.SelectedIndex = Convert.ToInt32(dr.GetValue(3)) - 1;
                sqlbaglanti.baglantiOff(baglanti);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            komut = new SqlCommand("insert into Kitap values (@a1,@a2,@a3)", baglanti=sqlbaglanti.baglantiOn());
            //baglanti.Open();
            komut.Parameters.AddWithValue("@a1", textBox1.Text);
            komut.Parameters.AddWithValue("@a2", comboBox1.SelectedIndex + 1);
            komut.Parameters.AddWithValue("@a3", comboBox2.SelectedIndex + 1);
            komut.ExecuteNonQuery();
            sqlbaglanti.baglantiOff(baglanti);
            this.Close();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            komut = new SqlCommand("update Kitap set KitapAdi=@a1,YazarID=@a2,KategoriID=@a3 where KitapID=" + ID, baglanti=sqlbaglanti.baglantiOn());
            //baglanti.Open();
            komut.Parameters.AddWithValue("@a1", textBox1.Text);
            komut.Parameters.AddWithValue("@a2", comboBox1.SelectedIndex + 1);
            komut.Parameters.AddWithValue("@a3", comboBox2.SelectedIndex + 1);
            komut.ExecuteNonQuery();
            sqlbaglanti.baglantiOff(baglanti);
            this.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        int deneme_x,deneme_y;
        bool haraket=false;
        private void Form4_MouseUp(object sender, MouseEventArgs e)
        {
            haraket=false;
        }

        private void Form4_MouseMove(object sender, MouseEventArgs e)
        {
            if (haraket)
            {
                this.SetDesktopLocation(MousePosition.X-deneme_x,MousePosition.Y-deneme_y);
            }
        }

        private void Form4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Y<=50)
            {
                deneme_x = e.X;
                deneme_y = e.Y;
                haraket = true;
            }
        }

      
    }
}
