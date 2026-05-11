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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GöreselProgramlama_Proje
{
    public partial class PersonelEkle : Form
    {
        public PersonelEkle()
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
        int ilceid = 0;

        //void ilceidbul()
        //{
        //    try
        //    {
        //        komut = new SqlCommand("select * from Ilceler where IlceAdi = @a1 and IlPlakaKodu = @a2", baglanti=sqlbaglanti.baglantiOn());
        //        komut.Parameters.AddWithValue("@a1", cbox_Ilce.Text);
        //        komut.Parameters.AddWithValue("@a2", cbox_Il.SelectedIndex + 1);
        //        //baglanti.Open();
        //        dr = komut.ExecuteReader();
        //        dr.Read();
        //        ilceid = Convert.ToInt32(dr.GetValue(0));
        //        sqlbaglanti.baglantiOff(baglanti);
        //    }
        //    catch (Exception ex)
        //    {
        //        sqlbaglanti.baglantiOff(baglanti);
        //        MessageBox.Show(ex.Message);
        //    }

        //}
        void temizle()
        {
            txt_PerAdi.Text = null;
            txt_PerAdres.Text = null;
            txt_PerEmail.Text = null;
            txt_PerSoyad.Text = null;
            txt_PerTc.Text = null;
            txt_PerTel.Text = null;
            cbox_Cinsiyet.SelectedIndex = 0;
            cbox_Il.SelectedIndex = 0;

        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbox_Ilce.SelectedIndex < 0 || cbox_Il.SelectedIndex < 0)
                {
                    MessageBox.Show("Lütfen il ilçe bilgilerini seçerek devam ediniz.");
                }
                else
                {
                  //  ilceidbul();
                    komut = new SqlCommand("insert into Personeller values (@a0,@a1,@a2,@a3,@a4,@a5,@a6,@a7,@a8 ,@a9,0,2 )" , baglanti=sqlbaglanti.baglantiOn());
                    //baglanti.Open();
                    komut.Parameters.AddWithValue("@a0", txt_PerTc.Text);
                    komut.Parameters.AddWithValue("@a1", txt_PerAdi.Text);
                    komut.Parameters.AddWithValue("@a2", txt_PerSoyad.Text);
                    komut.Parameters.AddWithValue("@a4", txt_PerEmail.Text);
                    komut.Parameters.AddWithValue("@a8", cbox_Il.SelectedIndex + 1);
                    komut.Parameters.AddWithValue("@a9", cbox_Ilce.SelectedValue.ToString());
                    komut.Parameters.AddWithValue("@a7", cbox_Cinsiyet.SelectedIndex);
                    komut.Parameters.AddWithValue("@a6", txt_PerAdres.Text);
                    komut.Parameters.AddWithValue("@a3", txt_PerTel.Text);
                    komut.Parameters.AddWithValue("@a5", "0000000000000");

                    komut.ExecuteNonQuery();
                    sqlbaglanti.baglantiOff(baglanti);
                    DialogResult msg= MessageBox.Show("Kayit başarili yeni bir kayit eklemek istermisiniz?","Tekrar Kaydet",MessageBoxButtons.OKCancel);
                    if (msg == DialogResult.OK)
                    {
                        temizle();
                    }
                    else
                    {
                        Form2 frm = new Form2();
                        frm.Show();
                        this.Close();
                    }
                    
                }
            }
            catch (Exception ex)
            {
                sqlbaglanti.baglantiOff(baglanti);
                MessageBox.Show(ex.Message);
            }
           
            
        }
        /*try
            {

            }
            catch (Exception ex)
            {
                sqlbaglanti.baglantiOff(baglanti);
                MessageBox.Show(ex.Message);
            }*/
        private void PersonelEkle_Load(object sender, EventArgs e)
        {
            try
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
            }
            catch (Exception ex)
            {
                sqlbaglanti.baglantiOff(baglanti);
                MessageBox.Show(ex.Message);
            }
           
        }

        private void cbox_Il_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Name", typeof(string));

            try
            {
                //baglanti.Open();
                SqlCommand komut = new SqlCommand("select * from Ilceler where IlPlakaKodu = @p1", baglanti=sqlbaglanti.baglantiOn());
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

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
           
        }

        private void PersonelEkle_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form2 frm = new Form2();
            frm.Show();
        }
    }
}
