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
    public partial class TeslimEt : Form
    {
        public TeslimEt()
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
        string txt1 = "", txt2 = "";
        void yenilekitap()
        {
            try
            {
                komut = new SqlCommand("SELECT * from Kitap where KitapID like '%" + textBox1.Text + "%' or KitapAdi like '%" + textBox1.Text + "%'", baglanti = sqlbaglanti.baglantiOn());
                da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                txt1 = textBox1.Text;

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

        void yenileuye()
        {
            try
            {

                komut = new SqlCommand("SELECT * from Uye where UyeID like '%" + textBox2.Text + "%' or  Ad like '%" + textBox2.Text + "%' or  Soyad like '%" + textBox2.Text + "%'or  Telefon like '%" + textBox2.Text + "%' or  Email like '%" + textBox2.Text + "%'", baglanti = sqlbaglanti.baglantiOn());
                da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView2.DataSource = dt;
                txt2 = textBox2.Text;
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
        private void TeslimEt_Load(object sender, EventArgs e)
        {
            yenilekitap();
            yenileuye();

        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
        }

        private void dataGridView2_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBox2.Text = dataGridView2.CurrentRow.Cells[0].Value.ToString();

        }



        private void button3_Click(object sender, EventArgs e)
        {


            if (textBox2.Text != txt2)
            {
                yenileuye();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != txt1)
            {
                yenilekitap();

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
            if (dataGridView1.SelectedRows.Count > 0 && dataGridView2.SelectedRows.Count > 0)
            {
                try
                {
                    komut = new SqlCommand("select count(*) from Odunc where UyeID ="+textBox2.Text+" and TeslimTarihi is null",baglanti=sqlbaglanti.baglantiOn());
                    dr= komut.ExecuteReader();
                    if (dr.Read())
                    {
                        if (Convert.ToInt32( dr.GetValue(0).ToString())< 3)
                        {
                            sqlbaglanti.baglantiOff(baglanti);
                            komut = new SqlCommand("insert into Odunc values (" + textBox1.Text + "," + textBox2.Text + ",'" + DateTime.Now.ToString("yyyy-MM-dd") + "',null)", baglanti = sqlbaglanti.baglantiOn());
                            komut.ExecuteNonQuery();
                            MessageBox.Show("Kayıt başarılı.");
                           
                        }
                        else
                        {
                            MessageBox.Show(textBox2.Text+" id li üyeye ait alınmış 3 kitap bulunmaktadır daha fazla alması mümkün degildir.");
                        }
                        textBox1.Text = "";
                        textBox2.Text = "";
                        yenilekitap();
                        yenileuye();
                    }
                   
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
           
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {


        }
    }
}
