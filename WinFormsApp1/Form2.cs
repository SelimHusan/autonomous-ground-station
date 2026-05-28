using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        TcpClient client;
        NetworkStream stream;
        Thread receiveThread;
        bool isRunning = false;

        // 1. Parametresiz Kurucu
        public Form2()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            btnAnaMenu.Click += btnAnaMenu_Click; // Ana menü butonu bağlandı
            this.Load += Form2_Load;
        }

        // 2. Hata Çözücü İkinci Kurucu
        public Form2(object gelenVeri)
        {
            InitializeComponent();
            button1.Click += button1_Click;
            btnAnaMenu.Click += btnAnaMenu_Click; // Ana menü butonu bağlandı
            this.Load += Form2_Load;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox1.Text = Properties.Settings.Default.LastIP;
        }

        private void ReceiveData()
        {
            StreamReader reader = new StreamReader(stream);
            while (isRunning)
            {
                try
                {
                    string data = reader.ReadLine();
                    if (data != null)
                    {
                        this.Invoke((MethodInvoker)delegate { ProcessData(data); });
                    }
                }
                catch { break; }
            }
        }

        private void ProcessData(string data)
        {
            if (data.StartsWith("[FUS]")) { rtbSensorVeri.AppendText(data.Substring(5) + "\n"); rtbSensorVeri.ScrollToCaret(); }
            else if (data.StartsWith("[KMT]")) { lblKomut.Text = data.Substring(5); }
            else if (data.StartsWith("[TMP]")) { lblSicaklik.Text = "Pi 5 Sıcaklık: " + data.Substring(5) + " °C"; }
            else if (data.StartsWith("[SOL]")) UpdateImg(pbSolKamera, data.Substring(5));
            else if (data.StartsWith("[SAG]")) UpdateImg(pbSagKamera, data.Substring(5));
            else if (data.StartsWith("[ANA]")) UpdateImg(pbIslemGormus, data.Substring(5));
            else if (data.StartsWith("[NKT]")) UpdateImg(pbNoktaBulutu, data.Substring(5));
        }

        private void UpdateImg(PictureBox pb, string base64)
        {
            try
            {
                byte[] b = Convert.FromBase64String(base64);
                using (MemoryStream ms = new MemoryStream(b))
                using (Image tempImage = Image.FromStream(ms))
                {
                    Image oldImage = pb.Image;
                    pb.Image = new Bitmap(tempImage);

                    if (oldImage != null)
                    {
                        oldImage.Dispose();
                    }
                }
            }
            catch (Exception)
            {
                // Bozuk veri gelirse sessizce yut
            }
        }

        // Raspberry Pi'ye Bağlan Butonu
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Properties.Settings.Default.LastIP = textBox1.Text;
                Properties.Settings.Default.Save();
                client = new TcpClient(textBox1.Text, 5000);
                stream = client.GetStream();
                isRunning = true;
                receiveThread = new Thread(ReceiveData) { IsBackground = true };
                receiveThread.Start();
                MessageBox.Show("Bağlantı Kuruldu!");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // YENİ: Ana Menüye Dön Butonunun Çalıştıracağı Kod
        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            BaglantiKapat(); // Önce arka plandaki Raspberry Pi bağlantısını güvenle kapatır

            if (this.Owner != null)
            {
                this.Owner.Show(); // Gizlenen Ana Menüyü (Form1) yeniden görünür yapar
            }

            this.Close(); // Form2'yi tamamen kapatır ve RAM'den temizler
        }

        // YENİ: Arka plandaki Thread ve Soketleri Kapatma Fonksiyonu
        private void BaglantiKapat()
        {
            isRunning = false; // Thread döngüsünü durdurur

            try
            {
                if (stream != null) { stream.Close(); stream.Dispose(); }
                if (client != null) { client.Close(); client.Dispose(); }
            }
            catch { }
        }

        // YENİ: Eğer butona basmak yerine sağ üstteki "X" kapatma tuşuna basarsan ana menüyü geri getiren koruma
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            BaglantiKapat();
            if (this.Owner != null && !this.Owner.Visible)
            {
                this.Owner.Show();
            }
            base.OnFormClosing(e);
        }

        private void lblKomut_Click(object sender, EventArgs e)
        {
        }
    }
}