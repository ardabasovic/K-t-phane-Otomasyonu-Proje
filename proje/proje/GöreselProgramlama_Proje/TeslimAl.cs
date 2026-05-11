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
    public partial class TeslimAl : Form
    {
        public TeslimAl()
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
        /*                komut = new SqlCommand("SELECT OduncID,k.KitapAdi,u.Ad,AlisTarihi,TeslimTarihi from Odunc o inner join Uye u on u.UyeID=o.UyeID inner join Kitap k on k.KitapID=o.KitapID", baglanti = sqlbaglanti.baglantiOn());
*/
        void yenile()
        {
            try
            {
                komut = new SqlCommand("SELECT OduncID,k.KitapAdi,u.Ad+' '+u.Soyad as [UyeAdi],AlisTarihi,TeslimTarihi from Odunc o inner join Uye u on u.UyeID=o.UyeID inner join Kitap k on k.KitapID=o.KitapID where TeslimTarihi is null " +
                    "and (u.Ad like '%"+textBox1.Text+ "%' or u.Soyad like '%"+textBox1.Text+"%' or o.AlisTarihi like '%"+textBox1.Text+"%' or k.KitapAdi like '%"+textBox1.Text+"%')", baglanti = sqlbaglanti.baglantiOn());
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                komut = new SqlCommand("update Odunc set TeslimTarihi ='"+DateTime.Now.ToString("yyyy-MM-dd")+"' where OduncID ="+oduncid, baglanti = sqlbaglanti.baglantiOn());
                if (oduncid !=0)
                {
                    komut.ExecuteNonQuery();
                    sqlbaglanti.baglantiOff(baglanti);
                    komut = new SqlCommand("select * from Odunc where OduncID=" + oduncid, baglanti = sqlbaglanti.baglantiOn());
                    dr= komut.ExecuteReader();
                    if (dr.Read())
                    {
                        TimeSpan tf=new TimeSpan();
                        tf=Convert.ToDateTime(dr.GetValue(4).ToString())- Convert.ToDateTime(dr.GetValue(3).ToString());
                        if (tf.Days <=15)
                        {
                            MessageBox.Show("Gününde getirildi borç yok.");
                        }
                        else
                        {
                            MessageBox.Show(tf.Days-15+" Gün geciktirdiğiniz için\n"+(tf.Days-15)*5+" TL Gecikme borcunuz var.");
                        }
                    }
                }
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                sqlbaglanti.baglantiOff(baglanti);
                yenile();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            yenile();
        }

        private void TeslimAl_Load(object sender, EventArgs e)
        {
            yenile();
        }
        int oduncid = 0;

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 frm = new Form2();
            frm.Show();
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            oduncid =int.Parse( dataGridView1.CurrentRow.Cells[0].Value.ToString());  
        }
    }
}
