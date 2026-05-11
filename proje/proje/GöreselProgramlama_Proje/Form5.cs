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
    public partial class Form5 : Form
    {
        public Form5()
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
        SqlDataReader dr;

        void yenile()
        {
            komut = new SqlCommand("select u.UyeID,c.CinsiyetTuru,u.Ad,u.Soyad,u.DogumTarihi,u.Telefon,u.Email, il.IlAdi,ilc.IlceAdi,u.AcikAdres from Uye u inner join Iller il on u.IlID=il.PlakaKodu inner join Ilceler ilc  on ilc.IlceID=u.IlceID inner join Cinsiyet c on c.CinsiyetID=u.CinsiyetID\r\n", baglanti=sqlbaglanti.baglantiOn());
            //baglanti.Open();
            da = new SqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            sqlbaglanti.baglantiOff(baglanti);
        }
        private void Form5_Load(object sender, EventArgs e)
        {
            //////baglanti = new SqlConnection("server=BICER\\MSSQLSERVER1;Initial Catalog=KUTUPHANE;Integrated Security=SSPI");
            yenile();
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            txt_UyeID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txt_UyeAdi.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString() +" "+ dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txt_UyeTel.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txt_Ililce.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString()+"/"+ dataGridView1.CurrentRow.Cells[8].Value.ToString();
            txt_Adres.Text = dataGridView1.CurrentRow.Cells[9].Value.ToString();
            txt_UyeCinsiyet.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txt_UyeEmail.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells[4].Value);
            

        }

        private void Form5_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form2 anamenu = new Form2();
            anamenu.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form6 uyeekle = new Form6();
            uyeekle.btntext = "Ekle";
            uyeekle.ID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            uyeekle.ShowDialog();
            yenile();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            komut = new SqlCommand("delete from Uye where UyeID = @a1",baglanti=sqlbaglanti.baglantiOn());
            komut.Parameters.AddWithValue("@a1", dataGridView1.CurrentRow.Cells[0].Value.ToString());
            //baglanti.Open();
            komut.ExecuteNonQuery();
            sqlbaglanti.baglantiOff(baglanti);
            yenile();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 uyeekle = new Form6();
            uyeekle.btntext = "Güncelle";
            uyeekle.ID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            uyeekle.ShowDialog();
            yenile();
        }
    }
}
