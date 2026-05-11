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
    public partial class Form6 : Form
    {
        public Form6()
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
        public string btntext = "", ID = "";

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Name", typeof(string));

            try
            {
                //baglanti.Open();
                SqlCommand komut = new SqlCommand("select * from Ilceler where IlPlakaKodu = @a1", baglanti=sqlbaglanti.baglantiOn());
                komut.Parameters.AddWithValue("@p1", cbox_Il.SelectedIndex + 1);
                SqlDataReader dr = komut.ExecuteReader();
                while (dr.Read())
                {

                    dataTable.Rows.Add(Convert.ToInt32(dr["IlceID"]), dr["IlceAdi"].ToString());
                }
                sqlbaglanti.baglantiOff(baglanti);
                cbox_Ilce.DataSource = dataTable;
                cbox_Ilce.DisplayMember = "Name";
                cbox_Ilce.ValueMember = "ID";

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
                sqlbaglanti.baglantiOff(baglanti);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (cbox_Ilce.SelectedIndex < 0 || cbox_Il.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen il ilçe bilgilerini seçerek devam ediniz.");
            }
            else
            {
               // ilceidbul();
                komut = new SqlCommand("update Uye set Ad=@a1,Soyad=@a2,Email=@a3,IlID=@a4,IlceID=@a5,CinsiyetID=@a6,AcikAdres=@a7,Telefon=@a8 ,DogumTarihi=@a9 where UyeID=" + ID, baglanti=sqlbaglanti.baglantiOn());
                //baglanti.Open();
                komut.Parameters.AddWithValue("@a1", txt_UyeAd.Text);
                komut.Parameters.AddWithValue("@a2", txt_UyeSoyad.Text);
                komut.Parameters.AddWithValue("@a3", txt_UyeEmail.Text);
                komut.Parameters.AddWithValue("@a4", cbox_Il.SelectedIndex + 1);
                komut.Parameters.AddWithValue("@a5", cbox_Ilce.SelectedValue.ToString());
                komut.Parameters.AddWithValue("@a6", cbox_Cinsiyet.SelectedIndex);
                komut.Parameters.AddWithValue("@a7", txt_Adres.Text);
                komut.Parameters.AddWithValue("@a8", txt_UyeTel.Text);
                komut.Parameters.AddWithValue("@a9", dateTimePicker1.Value);

                komut.ExecuteNonQuery();
                sqlbaglanti.baglantiOff(baglanti);
                this.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 frm = new Form2();
            frm.Show();
        }

        //void ilceidbul()
        //{
        //    komut = new SqlCommand("select * from Ilceler where IlceAdi = @a1 and IlPlakaKodu = @a2", baglanti=sqlbaglanti.baglantiOn());
        //    komut.Parameters.AddWithValue("@a1", cbox_Ilce.Text);
        //    komut.Parameters.AddWithValue("@a2", cbox_Il.SelectedIndex + 1);
        //    //baglanti.Open();
        //    dr = komut.ExecuteReader();
        //    dr.Read();
        //    ilceid = Convert.ToInt32(dr.GetValue(0));
        //    sqlbaglanti.baglantiOff(baglanti);
        //}
        private void button2_Click(object sender, EventArgs e)
        {
            if (cbox_Ilce.SelectedIndex < 0 || cbox_Il.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen il ilçe bilgilerini seçerek devam ediniz.");
            }
            else
            {


               // ilceidbul();
                komut = new SqlCommand("insert into Uye values (@a1,@a2,@a3,@a4,@a5,@a6,@a7,@a8,@a9)", baglanti=sqlbaglanti.baglantiOn());
                //baglanti.Open();
                komut.Parameters.AddWithValue("@a1", txt_UyeAd.Text);
                komut.Parameters.AddWithValue("@a2", txt_UyeSoyad.Text);
                komut.Parameters.AddWithValue("@a3", txt_UyeTel.Text);
                komut.Parameters.AddWithValue("@a4", txt_UyeEmail.Text);
                komut.Parameters.AddWithValue("@a5", txt_Adres.Text);
                komut.Parameters.AddWithValue("@a6", cbox_Cinsiyet.SelectedIndex);
                komut.Parameters.AddWithValue("@a7", cbox_Il.SelectedIndex + 1);
                komut.Parameters.AddWithValue("@a8", cbox_Ilce.SelectedValue.ToString());
                komut.Parameters.AddWithValue("@a9", dateTimePicker1.Value);
                komut.ExecuteNonQuery();
                sqlbaglanti.baglantiOff(baglanti);
                this.Close();

            }
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            //baglanti = new SqlConnection("server=BICER\\MSSQLSERVER1;Initial Catalog=KUTUPHANE;Integrated Security=SSPI");
            komut = new SqlCommand("select * from Iller", baglanti=sqlbaglanti.baglantiOn());
            //baglanti.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cbox_Il.Items.Add(dr.GetValue(1));
            }
            sqlbaglanti.baglantiOff(baglanti);
            //komut = new SqlCommand("select * from Kategori", baglanti=sqlbaglanti.baglantiOn());
            ////baglanti.Open();
            //dr = komut.ExecuteReader();
            //while (dr.Read())
            //{
            //    comboBox2.Items.Add(dr.GetValue(1));
            //}
            //sqlbaglanti.baglantiOff(baglanti);
            cbox_Il.SelectedIndex = 0;
            //comboBox2.SelectedIndex = 0;



            komut = new SqlCommand("select * from Cinsiyet", baglanti=sqlbaglanti.baglantiOn());
            //baglanti.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cbox_Cinsiyet.Items.Add(dr.GetValue(1));
            }
            sqlbaglanti.baglantiOff(baglanti);

            cbox_Cinsiyet.SelectedIndex = 0;


            if (btntext == "Ekle")
            {
                button3.Visible = false;
                button2.Visible = true;


            }
            else
            {
                button2.Visible = false;
                button3.Visible = true;
                komut = new SqlCommand("select * from Uye where UyeID=@a1", baglanti=sqlbaglanti.baglantiOn());
                komut.Parameters.AddWithValue("@a1", ID);
                //baglanti.Open();
                dr = komut.ExecuteReader();
                dr.Read();
                txt_UyeAd.Text = dr.GetValue(1).ToString();
                txt_UyeSoyad.Text = dr.GetValue(2).ToString();
                txt_UyeTel.Text=dr.GetValue(3).ToString();
                txt_UyeEmail.Text = dr.GetValue(4).ToString();
                txt_Adres.Text = dr.GetValue(5).ToString();
                dateTimePicker1.Value=Convert.ToDateTime(dr.GetValue(9));

                int a = Convert.ToInt32(dr.GetValue(7)) - 1;
                sqlbaglanti.baglantiOff(baglanti);

                cbox_Il.SelectedIndex = a;

                cbox_Ilce.Items.Clear();
                komut = new SqlCommand("select * from Ilceler where IlPlakaKodu = @a1", baglanti=sqlbaglanti.baglantiOn());
                komut.Parameters.AddWithValue("@a1", cbox_Il.SelectedIndex + 1);
                //baglanti.Open();
                dr = komut.ExecuteReader();
                while (dr.Read())
                {
                    cbox_Ilce.Items.Add(dr.GetValue(1));
                }
                sqlbaglanti.baglantiOff(baglanti);

                komut = new SqlCommand("select ilc.IlceAdi from Uye u inner join Iller il on u.IlID=il.PlakaKodu inner join Ilceler ilc  on ilc.IlceID=u.IlceID where UyeID=@a1", baglanti=sqlbaglanti.baglantiOn());
                komut.Parameters.AddWithValue("@a1", ID);
                //baglanti.Open();
                dr = komut.ExecuteReader();
                dr.Read();
                for (int i = 0; i < cbox_Ilce.Items.Count; i++)
                {
                //    MessageBox.Show(comboBox2.Items[i] + " " + dr.GetValue(0).ToString());
                    if (cbox_Ilce.Items[i].ToString()==dr.GetValue(0).ToString())
                    {
                        cbox_Ilce.SelectedIndex = i;
                        i = cbox_Ilce.Items.Count;
                    }
                }
                sqlbaglanti.baglantiOff(baglanti);

               

                komut = new SqlCommand("select CinsiyetID from Uye where UyeID="+ID, baglanti=sqlbaglanti.baglantiOn());
                //baglanti.Open();
                dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    if (dr.GetValue(0).ToString()=="False")
                    {
                        cbox_Cinsiyet.SelectedIndex = 0;
                    }
                    else
                    {
                        cbox_Cinsiyet.SelectedIndex = 1;
                    }
                }
                sqlbaglanti.baglantiOff(baglanti);
            }
        }
    }
}
