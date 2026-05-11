using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace GöreselProgramlama_Proje
{
    public partial class EpostaKontrol : Form
    {
        public EpostaKontrol()
        {
            InitializeComponent();
        }

               SqlConnection baglanti; sqlbaglanti sqlbaglanti=new sqlbaglanti();
        SqlCommand komut;

        private void EpostaKontrol_Load(object sender, EventArgs e)
        {
            //baglanti = new SqlConnection("server=BICER\\MSSQLSERVER1;Initial Catalog=KUTUPHANE;Integrated Security=SSPI");
        }
        private void textBox2_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtEposta.Text == "E-Posta" || txtEposta.Text == "Şifrenizi giriniz")
            {
                txtEposta.Text = "";
                txtEposta.ForeColor = Color.Black;
            }

        }
        Random random = new Random();
        int gerisay = 0;
        string kod = "";
        private void button3_Click(object sender, EventArgs e)
        {
            //if (txtEposta.Text != "")
            //{
            //    try
            //    {
            //        komut = new SqlCommand("select * from Personeller where KullaniciEmail=@a1", baglanti=sqlbaglanti.baglantiOn());
            //        komut.Parameters.AddWithValue("@a1", txtEposta.Text);
            //        //baglanti.Open();
            //        SqlDataReader dr;
            //        dr = komut.ExecuteReader();
            //        if (dr.Read())
            //        {
            //            kod = random.Next(1, 10) + "" + random.Next(1, 10) + "" + random.Next(1, 10) + "" + random.Next(1, 10);
            //            MailMessage sms = new MailMessage("kutuphanehizmetleri1@hotmail.com", txtEposta.Text, "GÜVENLİK KONTROLÜ", "Güvenlik kodunuzu kimseyle paylaşmayiniz.\nGüvenlik kodu:" + kod);
            //            SmtpClient smtpClient = new SmtpClient();
            //            smtpClient.Credentials = new System.Net.NetworkCredential("kutuphanehizmetleri1@hotmail.com", "kutuphane1.com");
            //            smtpClient.Port = 587;
            //            smtpClient.Host = "smtp-mail.outlook.com";
            //            smtpClient.EnableSsl = true;
            //            smtpClient.Send(sms);

            //            gerisay = int.Parse(label1.Text);
            //            btnKodAl.Enabled = false;
            //            label1.Visible = true;
            //            label5.Text = "E-postaniza kod gönderilmiştir.";
            //            sqlbaglanti.baglantiOff(baglanti);
            //            txtSifreKod.ReadOnly= false;
            //            btnGonderYenile.Enabled = true;
            //            timer1.Start();
            //        }
            //        else
            //        {
            //            MessageBox.Show("Girilen e-posta ya ait bir kullanici bulunmamaktadir.");
            //            sqlbaglanti.baglantiOff(baglanti);
            //        }

            //    }
            //    catch (Exception a)
            //    {
            //        MessageBox.Show("Lütefen e-postanizi kontrol ediniz.\nHata kodu:\n" + a.ToString());
            //        sqlbaglanti.baglantiOff(baglanti);
            //    }

            //}
            //else
            //{
            //    MessageBox.Show("Lütfen geçerli bir eposta giriniz.");
            //}

            if (!string.IsNullOrWhiteSpace(txtEposta.Text))
            {
                try
                {
                    using (SqlConnection baglanti = sqlbaglanti.baglantiOn())
                    {
                        // 1. Kullanıcı Kontrolü
                        SqlCommand check = new SqlCommand(
                            "SELECT COUNT(*) FROM Personeller WHERE KullaniciEmail=@mail", baglanti);
                        check.Parameters.AddWithValue("@mail", txtEposta.Text);

                        int exists = (int)check.ExecuteScalar();

                        if (exists == 0)
                        {
                            MessageBox.Show("Bu e-posta sistemde kayıtlı değil.");
                            return;
                        }

                        // 2. OTP Üret (Sadece üretmek yetmez, doğrulamak için bir yere kaydetmelisin)
                        Random rnd = new Random();
                        string otp = rnd.Next(100000, 999999).ToString();
                        kod = otp;

                        // BURADA: otp değişkenini veritabanında ilgili kullanıcı satırına 'DogrulamaKodu' olarak kaydedebilirsin.

                        // 3. Mail Hazırlama
                        using (MailMessage msg = new MailMessage())
                        {
                            msg.From = new MailAddress("kutuphanehizmetleri1@hotmail.com", "Kütüphane Hizmetleri");
                            msg.To.Add(txtEposta.Text);
                            msg.Subject = "Güvenlik Kodu (OTP)";
                            msg.Body = $"Sayın Kullanıcı,\n\nDoğrulama kodunuz: {otp}\n\nBu kod 5 dakika boyunca geçerlidir.";
                            msg.IsBodyHtml = false;

                            // 4. SMTP Ayarları
                            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                            {
                                smtp.EnableSsl = true;
                                smtp.UseDefaultCredentials = false;
                                smtp.Credentials = new NetworkCredential("kutuphanehizmetleri1@gmail.com", "zdgv ezrz orpi zlpy\r\n");
                                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                                smtp.Timeout = 15000; // 15 saniye

                                smtp.Send(msg);

                            }
                        }

                        MessageBox.Show("Güvenlik kodu başarıyla gönderildi. Lütfen e-postanızı kontrol edin.");
                        gerisay = int.Parse(label1.Text);
                        btnKodAl.Enabled = false;
                        label1.Visible = true;
                        label5.Text = "E-postaniza kod gönderilmiştir.";
                        sqlbaglanti.baglantiOff(baglanti);
                        txtSifreKod.ReadOnly = false;
                        btnGonderYenile.Enabled = true;
                        timer1.Start();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("E-posta gönderilirken bir hata oluştu: " + ex.Message);
                }
                finally
                {
                    // sqlbaglanti.baglantiOff(baglanti); // 'using' kullanıldığı için buna gerek kalmayabilir ancak yapınız gerektiriyorsa ekleyebilirsiniz.
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir e-posta adresi giriniz.");
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 frm = new Form1();
            frm.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (gerisay > 100)
            {
                label5.Text = "Kayit başarili.\nYönlendiriliyorsunuz.. " + (106 - gerisay);
                gerisay++;
                if (gerisay > 107)
                {
                    Form2 frm = new Form2();
                    frm.adminpersonel = 2;
                    this.Close();
                    frm.Show();
                }
            }
            else if (gerisay <= 60)
            {
                gerisay--;
                label1.Text = gerisay.ToString();
                if (gerisay == 0)
                {
                    btnKodAl.Enabled = true;
                    label1.Visible = false;
                    timer1.Stop();
                }
            }
        }

        string sifrecoz(string kulsifresi, bool uretcöz)
        {
            string yenisifre = "";
            string hamsifre = "";
            string[] sayilar = { "0", "a", "b", "c", "d", "e", "1", "2", "3", "8", "5" };
            char[] karakterler = { ';', '"', '\'', '\\', ' ', '@', '$', 'A', 'B', 'C', 'Ç', 'D', 'E', 'F', 'G', 'g', 'H', 'I', 'İ', 'J', 'K', 'L', 'M', 'N', 'O', 'Ö', 'P', 'R', 'S', 'Ş', 'T', 'U', 'Ü', 'V', 'Y', 'Z', 'W', 'Q', 'X', 'a', 'b', 'c', 'ç', 'd', 'e', 'f', 'g', 'g', 'h', 'i', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'ö', 'p', 'r', 's', 'ş', 't', 'u', 'ü', 'v', 'y', 'z', 'w', 'q', 'x', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '.', '_', '!', 'é', '+', '^', '%', '&', '/', '(', ')', '=', '?', '-', '/', '*', ',', '<', '>', '[', ']', '{', '}', '=', '|', '#', '£', '€', '₺' };
            // Yapimci.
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

        string kuladi = "";
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnGonderYenile.Text == "Kaydet")
                {
                    if (txtSifreKod.Text == txtEposta.Text)
                    {
                        try
                        {
                            // MessageBox.Show(kuladi + " " + sifrecoz(textBox2.Text, false));
                            komut = new SqlCommand("update Personeller set KullaniciSifre=@a1,IlkGiris=1 where KullaniciEmail=@a2", baglanti=sqlbaglanti.baglantiOn());
                            komut.Parameters.AddWithValue("@a2", kuladi);
                            komut.Parameters.AddWithValue("@a1", sifrecoz(txtEposta.Text, true).ToString());
                            //baglanti.Open();
                            komut.ExecuteNonQuery();
                            sqlbaglanti.baglantiOff(baglanti);
                            gerisay = 101;
                            label5.Text = "";
                            label5.Visible = true;
                            timer1.Start();
                        }
                        catch (Exception a)
                        {
                            sqlbaglanti.baglantiOff(baglanti);
                            MessageBox.Show("Bir sorunla karşilaşildi.\nYazalimciniza bu hatakodunu iletiniz:\n" + a.ToString());
                        }


                    }
                }
                else
                {
                    if ((txtSifreKod.Text == kod) && (kod.ToString() != ""))
                    {
                        kuladi = txtEposta.Text;
                        btnKodAl.Visible = false;
                        label1.Visible = false;
                        txtSifreKod.Text = "Şifrenizi tekrar giriniz";
                        txtEposta.Text = "Şifrenizi giriniz";
                        label5.Visible = false;
                        txtSifreKod.ForeColor = Color.DimGray;
                        txtEposta.ForeColor = Color.DimGray;
                        btnGonderYenile.Text = "Kaydet";
                    }
                    else
                    {
                        MessageBox.Show("Girilen kod hatalidir tekrar deneyiniz.");
                    }
                }
            }
            catch (Exception ex)
            {
                sqlbaglanti.baglantiOff(baglanti);
                MessageBox.Show(ex.Message);
            }


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtSifreKod.Text == "Şifrenizi tekrar giriniz")
            {
                txtSifreKod.Text = "";
                txtSifreKod.ForeColor = Color.Black;
            }
        }

        private void EpostaKontrol_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
        bool haraket = false;
        int haraket_x, haraket_y;
        private void EpostaKontrol_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Y <= 50)
            {
                haraket_x = e.X;
                haraket_y = e.Y;
                haraket = true;
            }
        }

        private void EpostaKontrol_MouseUp(object sender, MouseEventArgs e)
        {
            haraket = false;
        }

        private void EpostaKontrol_MouseMove(object sender, MouseEventArgs e)
        {
            if (haraket)
            {
                this.SetDesktopLocation(MousePosition.X - haraket_x, MousePosition.Y - haraket_y);
            }
        }
    }
}
