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
using System.Reflection;

namespace GöreselProgramlama_Proje
{
    public partial class Form10 : Form
    {
        public Form10()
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
        string tablo = "", kolon = "";
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable sil = new DataTable();
            dataGridView1.DataSource = sil;
            comboBox1.Items.Clear();
            textBox1.Visible = false;
            dateTimePicker1.Visible = false;
            textBox1.Text = "";
            comboBox2.Visible = false;
            if (comboBox3.Text == "Üyeler")
            {
                tablo = "Uye";
                comboBox1.Items.Add("UyeID");
                comboBox1.Items.Add("Ad");
                comboBox1.Items.Add("Soyad");
                comboBox1.Items.Add("Telefon");
                comboBox1.Items.Add("E-Posta");

            }
            if (comboBox3.Text == "Kitaplar")
            {
                tablo = "Kitap";
                comboBox1.Items.Add("KitapID");
                comboBox1.Items.Add("KitapAdi");
                comboBox1.Items.Add("Yazar Ad Soyad");
                comboBox1.Items.Add("Kategori");

            }
            if (comboBox3.Text == "Yazarlar")
            {
                tablo = "Yazar";
                comboBox1.Items.Add("YazarID");
                comboBox1.Items.Add("Ad");
                comboBox1.Items.Add("Soyad");

            }
            if (comboBox3.Text == "Ödünç Alinanlar")
            {
                tablo = "Odunc";
                comboBox1.Items.Add("OduncID");
                comboBox1.Items.Add("Kitap Adi");
                comboBox1.Items.Add("Üye Ad Soyad");
                comboBox1.Items.Add("AlisTarihi");
                comboBox1.Items.Add("TeslimTarihi");

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text != "UyeID" && comboBox1.Text != "KitapID" && comboBox1.Text != "YazarID" && comboBox1.Text != "OduncID" && comboBox1.Text != "AlisTarihi" && comboBox1.Text != "TeslimTarihi")
            {
                if (tablo == "Uye" || tablo == "Yazar")
                {
                    komut = new SqlCommand("select * from " + tablo + " where " + kolon + " like  @a3", baglanti=sqlbaglanti.baglantiOn());
                }
                else if (tablo == "Kitap")
                {
                    komut = new SqlCommand("select k.KitapID, k.KitapAdi, y.Ad + ' ' + y.Soyad, ka.KategoriAdi  from " + tablo + " k inner join Yazar y on k.YazarID = y.YazarID join Kategori ka on ka.KategoriID = k.KategoriID where "+kolon+" like @a3", baglanti=sqlbaglanti.baglantiOn());
                }
                else if (tablo == "Odunc")
                {
                    komut = new SqlCommand("select o.OduncID,k.KitapAdi,u.Ad+' '+u.Soyad as [Uye Adi],o.AlisTarihi,o.TeslimTarihi from Odunc o inner join Kitap k on k.KitapID=o.KitapID join Uye u on u.UyeID=o.UyeID where " + kolon + " like @a3", baglanti=sqlbaglanti.baglantiOn());
                }
                komut.Parameters.AddWithValue("@a3", '%' + textBox1.Text + '%');
            }
            else if (comboBox1.Text == "UyeID" || comboBox1.Text == "KitapID" || comboBox1.Text == "YazarID" || comboBox1.Text == "OduncID" || comboBox1.Text == "AlisTarihi" || comboBox1.Text == "TeslimTarihi")
            {
                if (tablo == "Uye")
                {
                    komut = new SqlCommand("select * from Uye where " + comboBox1.Text + " " + comboBox2.Text + " @a4", baglanti=sqlbaglanti.baglantiOn());
                }
                else if (tablo == "Kitap")
                {
                    komut = new SqlCommand("select k.KitapID, k.KitapAdi, y.Ad + ' ' + y.Soyad, ka.KategoriAdi  from " + tablo + " k inner join Yazar y on k.YazarID = y.YazarID join Kategori ka on ka.KategoriID = k.KategoriID where k." + comboBox1.Text + " " + comboBox2.Text + " @a4", baglanti=sqlbaglanti.baglantiOn());
                }
                else if (tablo == "Yazar")
                {
                    komut = new SqlCommand("select * from " + tablo + " where " + comboBox1.Text + " " + comboBox2.Text + " @a4", baglanti=sqlbaglanti.baglantiOn());
                }
                else if (tablo == "Odunc")
                {
                    komut = new SqlCommand("select o.OduncID,k.KitapAdi,u.Ad+' '+u.Soyad as [Uye Adi],o.AlisTarihi,o.TeslimTarihi from Odunc o inner join Kitap k on k.KitapID=o.KitapID join Uye u on u.UyeID=o.UyeID where " + comboBox1.Text + " " + comboBox2.Text + " @a5", baglanti=sqlbaglanti.baglantiOn());
                }
                //  komut.Parameters.AddWithValue("@a3", comboBox2.Text);
                // MessageBox.Show(dateTimePicker1.Value.ToString());
                komut.Parameters.AddWithValue("@a4", textBox1.Text);
                komut.Parameters.AddWithValue("@a5", dateTimePicker1.Value);


            }
            //baglanti.Open();
            da = new SqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            sqlbaglanti.baglantiOff(baglanti);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 frm = new Form2();
            frm.Show();
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            baglanti = new SqlConnection("server=BICER\\MSSQLSERVER1;initial catalog=KUTUPHANE; integrated security=SSPI");
            comboBox2.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Visible = false;
            comboBox2.Visible = false;
            textBox1.Visible = false;
            if (comboBox1.Text == "UyeID" || comboBox1.Text == "KitapID" || comboBox1.Text == "YazarID" || comboBox1.Text == "OduncID" )
            {
                textBox1.Visible = true;
                comboBox2.Visible = true;
                // textBox2.Visible = true;
            }
            else if (comboBox1.Text == "Ad" || comboBox1.Text == "Soyad" || comboBox1.Text == "Telefon" || comboBox1.Text == "KitapAdi")
            {
                kolon = comboBox1.Text;
                textBox1.Visible = true;

            }
            else if (comboBox1.Text == "Kitap Adi")
            {
                textBox1.Visible = true;
                kolon = "k.KitapAdi";
            }
            else if (comboBox1.Text == "Üye Ad Soyad")
            {
                textBox1.Visible = true;
                kolon = "u.Ad+' '+u.Soyad";
            }
            else if (comboBox1.Text == "AlisTarihi" || comboBox1.Text == "TeslimTarihi")
            {
                comboBox2.Visible = true;
                dateTimePicker1.Visible = true;
                // textBox2.Visible = true;
            }
            else if (comboBox1.Text == "Yazar Ad Soyad")
            {
                textBox1.Visible = true;
                kolon = "y.Ad+' '+y.Soyad";
            }
            else if (comboBox1.Text == "Kategori")
            {
                textBox1.Visible = true;
                kolon = "ka.KategoriAdi";
            }
            else if (comboBox1.Text == "E-Posta")
            {
                textBox1.Visible = true;
                kolon = "Email";
            }
        }
    }
}
