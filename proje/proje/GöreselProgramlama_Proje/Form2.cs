using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GöreselProgramlama_Proje
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public int adminpersonel=0;

        private void Form2_Load(object sender, EventArgs e)
        {
            // Belirli bir kontrol veya bölgeyi geçersiz kılma
            

            if (adminpersonel==1)
            {
                button10.Visible = true;
                label10.Visible=true;
            }
            else
            {
                button10.Visible = false;
                label10.Visible = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 kitaplar = new Form3();
            kitaplar.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form5 UyeIslem = new Form5();
            UyeIslem.Show();
            this.Close();
        }
        int farex, farey;
        bool harakte=false;

        private void Form2_MouseUp(object sender, MouseEventArgs e)
        {
            harakte=false;
        }

        private void Form2_MouseMove(object sender, MouseEventArgs e)
        {
            if (harakte)
            {
                this.SetDesktopLocation(MousePosition.X - farex, MousePosition.Y - farey);

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form7 Kategori = new Form7();
            Kategori.Show();
            this.Close();

        }

        private void button7_Click(object sender, EventArgs e)
        {

            Form9 Yazar = new Form9();
            Yazar.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form10 Yazar = new Form10();
            Yazar.Show();
            this.Close();
        }

      

        private void button10_Click(object sender, EventArgs e)
        {
            PersonelEkle per=new PersonelEkle();
            per.Show();
            this.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            TeslimEt teslimEt = new TeslimEt();
            teslimEt.Show();
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            TeslimAl teslimAl = new TeslimAl();
            teslimAl.Show();
            this.Close();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            AlinanKitaplar frm = new AlinanKitaplar();
            frm.Show();
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PersonelEkle per = new PersonelEkle();
            per.Show();
            this.Close();
        }

        private void Form2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Y <= 50)
            {
                harakte = true;
                farex = e.X;
                farey = e.Y;
            }
        }
    }
}
