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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace GöreselProgramlama_Proje
{
    public partial class YazarEkle : Form
    {
        public YazarEkle()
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

        SqlConnection baglanti;
        SqlCommand komut;
        SqlDataAdapter da;
        SqlDataReader dr;
        sqlbaglanti sqlbaglanti = new sqlbaglanti();
        public int ID = 0;
        private void YazarEkle_Load(object sender, EventArgs e)
        {
            if (ID != 0)
            {
                try
                {
                    komut = new SqlCommand("select * from Yazar where YazarID=" + ID, baglanti = sqlbaglanti.baglantiOn());
                    dr = komut.ExecuteReader();
                    if (dr.Read())
                    {
                        textBox1.Text = dr.GetValue(1).ToString();
                        textBox2.Text = dr.GetValue(2).ToString();
                        dateTimePicker1.Value = Convert.ToDateTime(dr.GetValue(3).ToString());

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
                button1.Visible = false;
                button3.Visible = true;
            }
            else
            {
                button1.Visible = true;
                button3.Visible = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                komut = new SqlCommand("update yazar set Ad='"+textBox1.Text+ "',Soyad='"+textBox2.Text+"',DogumTarihi='"+dateTimePicker1.Value.ToString("yyyy-MM-dd")+"' where YazarID=" + ID, baglanti = sqlbaglanti.baglantiOn());
                komut.ExecuteReader();
               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                sqlbaglanti.baglantiOff(baglanti);
                this.Close();

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                komut = new SqlCommand("insert into yazar values ('" + textBox1.Text + "','" + textBox2.Text + "','" + dateTimePicker1.Value.ToString("yyyy-MM-dd") + "') ", baglanti = sqlbaglanti.baglantiOn());
                komut.ExecuteReader();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                sqlbaglanti.baglantiOff(baglanti);
                this.Close();
            }
        }
    }
}
