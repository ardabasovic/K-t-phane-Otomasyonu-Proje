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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
               SqlConnection baglanti; sqlbaglanti sqlbaglanti=new sqlbaglanti();
        SqlCommand komut;
        SqlDataAdapter da;
        void yenile()
        {
            //baglanti.Open();
            komut = new SqlCommand("SELECT k.KitapID,k.KitapAdi,y.Ad+' '+y.Soyad as[YazarAdi],ka.KategoriAdi FROM Kitap k inner join Kategori ka on ka.KategoriID=k.KategoriID inner join Yazar y on y.YazarID = k.YazarID", baglanti=sqlbaglanti.baglantiOn());
            da = new SqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            sqlbaglanti.baglantiOff(baglanti);
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            //baglanti = new SqlConnection("server=BICER\\MSSQLSERVER1;Initial Catalog=KUTUPHANE;Integrated Security=SSPI");
            yenile();
            
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 kitapekle = new Form4();
            kitapekle.btntext = "Ekle";
            kitapekle.ShowDialog();
            yenile();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            komut = new SqlCommand("delete from Kitap where KitapID = @a1",baglanti=sqlbaglanti.baglantiOn());
            komut.Parameters.AddWithValue("@a1", dataGridView1.CurrentRow.Cells[0].Value);
            //baglanti.Open();
            komut.ExecuteNonQuery();
            sqlbaglanti.baglantiOff(baglanti);
            yenile();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 kitapekle = new Form4();
            kitapekle.btntext = "Güncelle";
            kitapekle.ID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            kitapekle.ShowDialog();
            yenile();
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form2 anamenu = new Form2();
            anamenu.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        int deneme_X,deneme_Y;
        bool haraket = false;

        private void Form3_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Y <=50)
            {
                deneme_Y = e.Y;
                deneme_X= e.X;
                haraket = true;
            }
        }

        private void Form3_MouseUp(object sender, MouseEventArgs e)
        {
            haraket = false; 
        }

        private void Form3_MouseMove(object sender, MouseEventArgs e)
        {
            if (haraket)
            {
                this.SetDesktopLocation(MousePosition.X-deneme_X,MousePosition.Y-deneme_Y);
            }
        }
    }
}
