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

namespace GöreselProgramlama_Proje
{
    public partial class AlinanKitaplar : Form
    {
        public AlinanKitaplar()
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
        SqlConnection baglanti; sqlbaglanti sqlbaglanti = new sqlbaglanti();
        SqlCommand komut;
        SqlDataReader dr;
        SqlDataAdapter da;
       
        void yenile()
        {
            try
            {
                komut = new SqlCommand("SELECT OduncID,k.KitapAdi,u.Ad+' '+u.Soyad as [UyeAdi],AlisTarihi,TeslimTarihi from Odunc o inner join Uye u on u.UyeID=o.UyeID inner join Kitap k on k.KitapID=o.KitapID where " +
                    " (u.Ad like '%" + textBox1.Text + "%' or u.Soyad like '%" + textBox1.Text + "%' or o.AlisTarihi like '%" + textBox1.Text + "%' or k.KitapAdi like '%" + textBox1.Text + "%')", baglanti = sqlbaglanti.baglantiOn());
                da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                sqlbaglanti.baglantiOff(baglanti);
            }

        }
        private void AlinanKitaplar_Load(object sender, EventArgs e)
        {
            yenile();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 frm = new Form2();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            yenile();
        }
    }
}
