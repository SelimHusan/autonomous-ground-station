using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly string baglantiYolu = "Data Source=bilgiler.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
            btnIHAModu.Click += btnIHAModu_Click;
            btnKalibrasyon.Click += btnKalibrasyon_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panelGiris.Visible = true;
            panelSecim.Visible = false;

            if (Properties.Settings.Default.BeniHatirla == true)
            {
                txtKullaniciAdi.Text = Properties.Settings.Default.KullaniciAdi;
                checkBoxBeniHatirla.Checked = true;
            }
        }

        // GİRİŞ YAP
        private void button1_Click(object sender, EventArgs e)
        {
            bool girisBasarili = false;
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
                {
                    baglanti.Open();
                    string sorgu = "SELECT * FROM Kullanicilar WHERE kadi=@kadi AND sifre=@sifre";
                    using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text);
                        komut.Parameters.AddWithValue("@sifre", txtSifre.Text);
                        using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                        {
                            if (okuyucu.HasRows) girisBasarili = true;
                            else MessageBox.Show("Hatalı kullanıcı adı veya şifre!");
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Giriş hatası: " + hata.Message);
                return;
            }

            if (girisBasarili)
            {
                if (checkBoxBeniHatirla.Checked == true)
                {
                    Properties.Settings.Default.KullaniciAdi = txtKullaniciAdi.Text;
                    Properties.Settings.Default.BeniHatirla = true;
                }
                else
                {
                    Properties.Settings.Default.KullaniciAdi = "";
                    Properties.Settings.Default.BeniHatirla = false;
                }
                Properties.Settings.Default.Save();

                panelGiris.Visible = false;
                panelSecim.Visible = true;
                this.Text = "ENGCO - ANA KONTROL MERKEZİ";
            }
        }

        // KAYIT OL
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!");
                return;
            }
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
                {
                    baglanti.Open();
                    string tabloOlustur = "CREATE TABLE IF NOT EXISTS Kullanicilar (kadi TEXT, sifre TEXT)";
                    using (SQLiteCommand komutOlustur = new SQLiteCommand(tabloOlustur, baglanti)) { komutOlustur.ExecuteNonQuery(); }

                    string veriEkle = "INSERT INTO Kullanicilar (kadi, sifre) VALUES (@p1, @p2)";
                    using (SQLiteCommand komutEkle = new SQLiteCommand(veriEkle, baglanti))
                    {
                        komutEkle.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);
                        komutEkle.Parameters.AddWithValue("@p2", txtSifre.Text);
                        komutEkle.ExecuteNonQuery();
                    }
                    MessageBox.Show("Başarıyla kayıt oldun!");
                }
            }
            catch (Exception hata) { MessageBox.Show("Kayıt hatası: " + hata.Message); }
        }

        // OTOMOBİL MODU -> Senin kameralı dolu Form2 ekranını açar, Form1'i gizler
        private void btnOtomobilModu_Click(object sender, EventArgs e)
        {
            // Form2 yerine artık doğrudan senin boş olan FormOtomobil ekranını açıyoruz
            FormOtomobil frmOto = new FormOtomobil(this);
            frmOto.Show();
            this.Hide(); // Form1'i gizle
        }

        // İHA MODU -> Boş duran FormIHA'yı açar, Form1'i gizler
        private void btnIHAModu_Click(object sender, EventArgs e)
        {
            FormIHA frmIha = new FormIHA(this);
            frmIha.Show();
            this.Hide();
        }

        // KALİBRASYON MODU -> Bu da senin kameralı dolu Form2 ekranını açar, Form1'i gizler
        private void btnKalibrasyon_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show(this); // Form1'i, Form2'nin sahibi olarak kaydeder
            this.Hide();   // Ana menüyü gizler
        }
    }
}