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
using System.Net;
using System.Net.Mail;


namespace GöreselProgramlama_Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        void placeholder(System.Windows.Forms.TextBox txt,string metin) {
            txt.Enter += (sender, e) => {
                if (txt.Text ==metin)
                {

                }
            };
        }

        SqlConnection baglanti; sqlbaglanti sqlbaglanti=new sqlbaglanti();
        SqlCommand komut;


        string sifrecoz(string kulsifresi, bool uretcöz)
        {
            string yenisifre = "";
            string hamsifre = "";
            string[] sayilar = { "0", "a", "b", "c", "d", "e", "1", "2", "3", "8", "5" };
            char[] karakterler = { ';', '"', '\'', '\\', ' ', '@', '$', 'A', 'B', 'C', 'Ç', 'D', 'E', 'F', 'G', 'g', 'H', 'I', 'İ', 'J', 'K', 'L', 'M', 'N', 'O', 'Ö', 'P', 'R', 'S', 'Ş', 'T', 'U', 'Ü', 'V', 'Y', 'Z', 'W', 'Q', 'X', 'a', 'b', 'c', 'ç', 'd', 'e', 'f', 'g', 'g', 'h', 'i', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'ö', 'p', 'r', 's', 'ş', 't', 'u', 'ü', 'v', 'y', 'z', 'w', 'q', 'x', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '.', '_', '!', 'é', '+', '^', '%', '&', '/', '(', ')', '=', '?', '-', '/', '*', ',', '<', '>', '[', ']', '{', '}', '=', '|', '#', '£', '€', '₺' };
            // Sadece " ; \ karakterleri şifre olarak kullanilmasi yasaktir.
            // Kullanilabilecek lakin gözden kaçan karakterleri "karakterler" dizisine eklemeniz yeterli olacaktir. E.B.

            if (uretcöz)
            {
                for (int i = 0; i < kulsifresi.Length; i++)
                {
                    int sayi1 = 0;
                    for (int j = 0; j < karakterler.Length; j++)
                    {
                        if (kulsifresi[i] == karakterler[j])
                        {
                            sayi1 = j;
                            j = karakterler.Length;
                        }
                    }
                    yenisifre = yenisifre + sayilar[sayi1 / 10];
                    yenisifre = yenisifre + sayilar[sayi1 % 10];
                }
                hamsifre = yenisifre;
            }
            else
            {
                string yeri = "";
                for (int i = 0; i < kulsifresi.Length; i++)
                {
                    if (yeri.Length == 2)
                    {
                        yeri = "";
                    }
                    yeri = yeri + kulsifresi[i];
                    if (yeri.Length == 2)
                    {
                        string yeriniz = "";
                        for (int k = 0; k < 2; k++)
                        {
                            for (int l = 0; l < 10; l++)
                            {
                                if (sayilar[l] == yeri[k].ToString())
                                {
                                    yeriniz = yeriniz + l.ToString();
                                }
                            }
                        }
                        int a = Convert.ToInt16(yeriniz);
                        hamsifre = hamsifre + karakterler[a];
                    }

                }
            }
            
            
            return hamsifre;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                //baglanti = new SqlConnection("server=BICER\\MSSQLSERVER1;Initial Catalog=KUTUPHANE;Integrated Security=SSPI");
                linkSifreal.Text = "Şifremi unuttum\nveya şifre alin";
            }
            catch (Exception)
            {

                throw;
            }
           

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //if (textBox1.Text == "")
            //{
            //    label3.Visible = true;
            //    textBox1.Text = "@KullaniciAdi";
            //    textBox1.ReadOnly = true;
            //}
            //else
            //{
            //    label3.Visible = false;
            //}
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //if (textBox2.Text == "")
            //{
            //    label4.Visible = true;
            //    textBox2.Text = "Şifre";
            //    textBox2.ReadOnly = true;
            //}
            //else
            //{
            //    label4.Visible = false;
            //}

        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_MouseDown(object sender, MouseEventArgs e)
        {
            txtSifre.PasswordChar = txtEmail.PasswordChar;

        }

        private void button3_MouseUp(object sender, MouseEventArgs e)
        {
            if (txtSifre.Text!="Şifre")
            {
                txtSifre.PasswordChar = '*';

            }
        }

        private void textBox2_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            /*
            MailMessage sms = new MailMessage("kutuphanehizmetleri1@hotmail.com", "onurgngr98@gmail.com", "GÜVENLİK KONTROLÜ","");
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Credentials = new System.Net.NetworkCredential("kutuphanehizmetleri1@hotmail.com", "kutuphane1.com");
            smtpClient.Port = 587;
            smtpClient.Host = "smtp-mail.outlook.com";
            smtpClient.EnableSsl = true;
            smtpClient.Send(sms);
            */
            //bool girdimi = false;
            //komut = new SqlCommand("select * from Personeller where KulAdi=@a1 and KulSifre=@a2", baglanti=sqlbaglanti.baglantiOn());
            //komut.Parameters.AddWithValue("@a1",textBox1.Text);
            //komut.Parameters.AddWithValue("@a2", sifrecoz(textBox2.Text, true));

            //SqlDataAdapter da=new SqlDataAdapter(komut);
            ////baglanti.Open();
            //dr = komut.ExecuteReader();
            //while (dr.Read())
            //{
            //    if (textBox1.Text == dr.GetValue(2).ToString())
            //    {
            //        if (sifrecoz(textBox2.Text, true) == dr.GetValue(3).ToString())
            //        {
            //            girdimi = true;
            //            sqlbaglanti.baglantiOff(baglanti);
            //            Form2 AnaMenu = new Form2();
            //            // AnaMenu.Kuladi = textBox1.Text;
            //            this.Hide();
            //            AnaMenu.Show();
            //            break;
            //        }
            //    }
            //}
            //if (girdimi != true)
            //{
            //    sqlbaglanti.baglantiOff(baglanti);
            //    MessageBox.Show("Girmiş oldugunuz kullanici adi veya şifresi hatalidir.\nTekrar deneyiniz...");
            //}
            bool girdimi = false;

            try
            {
                komut = new SqlCommand("select * from Personeller", baglanti=sqlbaglanti.baglantiOn());
                SqlDataReader dr;
                //baglanti.Open();
                dr = komut.ExecuteReader();
                while (dr.Read())
                {
                    if (txtEmail.Text == dr.GetValue(5).ToString())
                    {
                        if (dr.GetValue(11).ToString() != "False")
                        {
                            if (sifrecoz(txtSifre.Text, true) == dr.GetValue(6).ToString())
                            {
                                girdimi = true;
                                Form2 AnaMenu = new Form2();
                                AnaMenu.adminpersonel = Convert.ToInt16(dr["UnvanID"].ToString());
                                // AnaMenu.Kuladi = textBox1.Text;
                                sqlbaglanti.baglantiOff(baglanti);
                                this.Hide();
                                AnaMenu.Show();
                                break;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Girilen kullanicinin şifresi oluşturulmamiş.\nLütfen Şifre al bölümünden şifrenizi oluşturunuz.");
                            sqlbaglanti.baglantiOff(baglanti);
                            girdimi = true;
                            break;
                        }
                    }


                }
                if (girdimi != true)
                {
                    sqlbaglanti.baglantiOff(baglanti);
                    MessageBox.Show("Girmiş oldugunuz kullanici adi veya şifresi hatalidir.\nTekrar deneyiniz...");
                }
            }
            catch (Exception ex)
            {
                sqlbaglanti.baglantiOff(baglanti);
                MessageBox.Show(ex.Message);
            }

        }



        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
            //if (textBox1.Text == "")
            //{
            //    textBox1.Text = "@KullaniciAdi";
            //    textBox1.ReadOnly = true;
            //}
        }

        private void textBox2_MouseLeave(object sender, EventArgs e)
        {
            //if (textBox2.Text == "")
            //{
            //    textBox2.Text = "Şifre";
            //    textBox2.ReadOnly = true;

            //}
        }

        private void textBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtEmail.Text == "@KullaniciAdi")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.DimGray;

            }
       


            if (txtSifre.Text == "")
            {
                txtSifre.Text = "Şifre";
                txtSifre.PasswordChar = '\0';

                txtSifre.ForeColor = Color.Silver;

            }
        }

        private void textBox2_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtSifre.Text == "Şifre")
            {
                txtSifre.Text = "";
                txtSifre.PasswordChar = '*';

                txtSifre.ForeColor = Color.DimGray;

            }
            if (txtEmail.Text == "")
            {
                txtEmail.ForeColor = Color.Silver;

                txtEmail.Text = "@KullaniciAdi";
            }


           
        }


        

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        bool harakte = false;

        private void Form1_MouseEnter(object sender, EventArgs e)
        {
         
        }
        int farex, farey;
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Y <=50)
            {
                harakte = true;
                farex = e.X;
                farey = e.Y;
            }
           

        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            harakte = false;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            EpostaKontrol epos=new EpostaKontrol();
            epos.Show();
            this.Hide();
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                txtEmail.Text = "@KullaniciAdi";
                txtEmail.ForeColor = Color.Silver;

            }
            textBox3.Focus();

            if (txtSifre.Text == "")
            {
                txtSifre.Text = "Şifre";
                txtSifre.PasswordChar = '\0';

                txtSifre.ForeColor = Color.Silver;

            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Tab)
            {
                if (txtEmail.Text == "")
                {
                    txtEmail.Text = "@KullaniciAdi";
                }


                if (txtSifre.Text == "")
                {
                    txtSifre.Text = "Şifre";
                    txtSifre.PasswordChar= '\0';
                    txtSifre.ForeColor = Color.Silver;

                }
            }
        }

      
      

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (harakte)
            {
                this.SetDesktopLocation(MousePosition.X-farex, MousePosition.Y-farey);

            }
        }
    }
}
