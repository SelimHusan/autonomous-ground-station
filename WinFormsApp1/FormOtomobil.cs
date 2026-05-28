using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FormOtomobil : Form
    {
        private readonly Form anaForm;
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;
        private bool isRunning = false;
        private Image orjinalDireksiyon;

        public FormOtomobil(Form gelenForm)
        {
            InitializeComponent();
            anaForm = gelenForm;

            this.FormClosing += FormOtomobil_FormClosing;
            this.Load += FormOtomobil_Load;

            if (btnGeriDon != null)
            {
                btnGeriDon.Click -= btnGeriDon_Click;
                btnGeriDon.Click += btnGeriDon_Click;
            }
        }

        private void FormOtomobil_Load(object sender, EventArgs e)
        {
            try { if (pbDireksiyon != null) orjinalDireksiyon = pbDireksiyon.Image; } catch { }

            string kayitliIP = Properties.Settings.Default.LastIP;
            if (string.IsNullOrEmpty(kayitliIP))
            {
                MessageBox.Show("Hafızada kayıtlı IP bulunamadı!");
                this.Close();
                return;
            }

            if (lblKomut != null) lblKomut.Text = "Pİ 5'E BAĞLANILIYOR...";
            if (lblStatusLed != null) { lblStatusLed.Text = "● BAĞLANILIYOR"; lblStatusLed.ForeColor = Color.Orange; }

            Thread connectThread = new Thread(() =>
            {
                try
                {
                    client = new TcpClient();

                    // TCP_NODELAY: Nagle algoritmasını devre dışı bırak
                    // Küçük paketlerin bekletilmesini önler, senkron gecikmeyi giderir
                    client.NoDelay = true;

                    var result = client.BeginConnect(kayitliIP, 5000, null, null);
                    if (!result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3)))
                        throw new Exception("Zaman aşımı!");

                    client.EndConnect(result);
                    stream = client.GetStream();
                    isRunning = true;

                    receiveThread = new Thread(ReceiveData) { IsBackground = true };
                    receiveThread.Start();

                    if (this.IsHandleCreated && !this.IsDisposed)
                    {
                        this.BeginInvoke((MethodInvoker)delegate {
                            if (lblKomut != null) lblKomut.Text = "BAĞLANTI AKTİF";
                            if (lblStatusLed != null) { lblStatusLed.Text = "● BAĞLI"; lblStatusLed.ForeColor = Color.LimeGreen; }
                        });
                    }
                }
                catch
                {
                    if (this.IsHandleCreated && !this.IsDisposed)
                    {
                        this.BeginInvoke((MethodInvoker)delegate {
                            if (lblStatusLed != null) { lblStatusLed.Text = "● BAĞLANTI YOK"; lblStatusLed.ForeColor = Color.Red; }
                            this.Close();
                        });
                    }
                }
            })
            { IsBackground = true };

            connectThread.Start();
        }

        private void ReceiveData()
        {
            // DÜZELTME 1: Buffer 1MB'a çıkarıldı
            // Varsayılan 4096 byte base64 kamera verisini parçalıyordu,
            // bu sağ/sol kamera arasındaki senkron bozukluğunun ana sebebiydi
            using var reader = new StreamReader(
                stream,
                System.Text.Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024 * 1024
            );

            while (isRunning)
            {
                try
                {
                    string data = reader.ReadLine();
                    if (data == null) break;

                    if (isRunning && this.IsHandleCreated && !this.IsDisposed)
                    {
                        this.BeginInvoke((MethodInvoker)delegate { ProcessData(data); });
                    }
                }
                catch
                {
                    if (client == null || !client.Connected) break;
                    Thread.Sleep(5);
                }
            }
        }

        private void ProcessData(string data)
        {
            try
            {
                if (data.Length < 5 || this.IsDisposed) return;

                string tag = data.Substring(0, 5);
                string payload = data.Substring(5).Trim();

                if (tag == "[FUS]")
                {
                    if (rtbSensorVeri != null)
                    {
                        rtbSensorVeri.AppendText(payload + "\n");
                        rtbSensorVeri.ScrollToCaret();
                    }
                }
                else if (tag == "[TMP]")
                {
                    if (lblSicaklik != null)
                        lblSicaklik.Text = "Pi 5 Sıcaklık: " + payload + " °C";
                }
                else if (tag == "[SOL]")
                {
                    if (pbSolKamera != null) UpdateImg(pbSolKamera, payload);
                }
                else if (tag == "[SAG]")
                {
                    if (pbSagKamera != null) UpdateImg(pbSagKamera, payload);
                }
                else if (tag == "[KMT]")
                {
                    if (lblKomut != null) lblKomut.Text = "YAPAY ZEKA KOMUTU: " + payload;
                    DireksiyonuDondur(payload);
                }
            }
            catch { }
        }

        private static void UpdateImg(PictureBox pb, string base64)
        {
            try
            {
                if (pb == null || string.IsNullOrEmpty(base64)) return;

                // DÜZELTME 2: Whitespace ve satır sonu temizle
                base64 = base64.Trim().Replace("\r", "").Replace("\n", "");

                // DÜZELTME 3: Eksik base64 padding tamamla
                int mod = base64.Length % 4;
                if (mod != 0)
                    base64 = base64.PadRight(base64.Length + (4 - mod), '=');

                byte[] b = Convert.FromBase64String(base64);

                // DÜZELTME 4: using KALDIRILDI
                // Image.FromStream altındaki stream'in açık kalmasını gerektirir
                // using ile kapatınca görüntü bozuluyor ve senkron kayıyordu
                var ms = new MemoryStream(b);
                Image yeniResim = Image.FromStream(ms);

                Image oldImage = pb.Image;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.Image = yeniResim;

                oldImage?.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("UpdateImg hata: " + ex.Message);
            }
        }

        private void DireksiyonuDondur(string komut)
        {
            if (orjinalDireksiyon == null || pbDireksiyon == null || this.IsDisposed) return;
            float aci = 0f;
            if (komut.Contains("SOL")) aci = -45f;
            else if (komut.Contains("SAG")) aci = 45f;
            pbDireksiyon.Image = RotateImage(orjinalDireksiyon, aci);
        }

        private static Bitmap RotateImage(Image img, float rotationAngle)
        {
            Bitmap bmp = new Bitmap(img.Width, img.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.TranslateTransform((float)bmp.Width / 2, (float)bmp.Height / 2);
                g.RotateTransform(rotationAngle);
                g.TranslateTransform(-(float)bmp.Width / 2, -(float)bmp.Height / 2);
                g.DrawImage(img, new Point(0, 0));
            }
            return bmp;
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormOtomobil_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning = false;
            stream?.Close();
            client?.Close();
            if (anaForm != null) anaForm.Show();
        }

        private void lblSicaklik_Click(object sender, EventArgs e) { }
        private void lblKomut_Click(object sender, EventArgs e) { }
        private void btnBaslat_Click(object sender, EventArgs e) { }
    }
}