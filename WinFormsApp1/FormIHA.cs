using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FormIHA : Form
    {
        private readonly Form anaForm;
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;
        private bool isRunning = false;

        public FormIHA(Form gelenForm)
        {
            InitializeComponent();
            anaForm = gelenForm;

            this.FormClosing += FormIHA_FormClosing;
            this.Load += FormIHA_Load;

            if (btnGeriDon != null)
            {
                btnGeriDon.Click -= btnGeriDon_Click;
                btnGeriDon.Click += btnGeriDon_Click;
            }
        }

        private void FormIHA_Load(object sender, EventArgs e)
        {
            string kayitliIP = Properties.Settings.Default.LastIP;
            if (string.IsNullOrEmpty(kayitliIP))
            {
                MessageBox.Show("IP bulunamadı!");
                this.Close();
                return;
            }

            if (rtbGpsVeri != null) rtbGpsVeri.AppendText("[*] İHA SİSTEMLERİ HAZIR...\n");

            Thread connectThread = new Thread(() =>
            {
                try
                {
                    client = new TcpClient();
                    var result = client.BeginConnect(kayitliIP, 5000, null, null);
                    if (!result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3)))
                        throw new Exception("Zaman aşımı!");

                    client.EndConnect(result);
                    stream = client.GetStream();
                    isRunning = true;

                    receiveThread = new Thread(ReceiveData) { IsBackground = true };
                    receiveThread.Start();
                }
                catch
                {
                    if (this.IsHandleCreated && !this.IsDisposed)
                    {
                        this.BeginInvoke((MethodInvoker)delegate { this.Close(); });
                    }
                }
            })
            { IsBackground = true };

            connectThread.Start();
        }

        private void ReceiveData()
        {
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

                if (tag == "[SOL]")
                {
                    if (pbIhaKamera != null) UpdateImg(pbIhaKamera, payload);
                }
                else if (tag == "[FUS]")
                {
                    if (rtbGpsVeri != null)
                    {
                        rtbGpsVeri.AppendText(payload + "\n");
                        rtbGpsVeri.ScrollToCaret();
                    }
                    SensorleriGuncelle(payload);
                }
                else if (tag == "[TMP]")
                {
                    if (rtbGpsVeri != null)
                        rtbGpsVeri.AppendText("CPU Sıcaklık: " + payload + " °C\n");
                }
                else if (tag == "[KMT]")
                {
                    if (rtbGpsVeri != null)
                        rtbGpsVeri.AppendText("Karar Motoru: " + payload + "\n");

                    // Karar motoruna göre label1'e durum yaz
                    if (label1 != null)
                    {
                        if (payload.Contains("[ILERI]"))
                            label1.Text = "▲ İLERİ GİDİYOR";
                        else if (payload.Contains("[DUR]"))
                            label1.Text = "■ DURDU";
                        else if (payload.Contains("[SOL]"))
                            label1.Text = "◄ SOLA KIRIYOR";
                        else if (payload.Contains("[SAG]"))
                            label1.Text = "► SAĞA KIRIYOR";
                        else if (payload.Contains("[DIKKAT]"))
                            label1.Text = "⚠ YAVASLIYOR";
                        else
                            label1.Text = payload; // Bilinmeyen komutları direkt yaz
                    }
                }
            }
            catch { }
        }

        private void SensorleriGuncelle(string payload)
        {
            try
            {
                // Örnek payload:
                // "Merkez(Ultra+Cam): 40.5 cm | SOL: 30 cm | SAG: -1 cm |
                //  Pitch: 12.4 | Roll: -5.2 | Yaw: 178.3 |
                //  Irtifa: 0.0 cm | Hiz: 1.23 m/s | Batarya: 1.25 V"
                string[] parcalar = payload.Split('|');

                foreach (string parca in parcalar)
                {
                    string temiz = parca.Trim();

                    if (temiz.StartsWith("Pitch:"))
                    {
                        string val = temiz.Substring("Pitch:".Length).Trim();
                        if (lblPitch != null)
                            lblPitch.Text = "PITCH: " + val + "°";
                    }
                    else if (temiz.StartsWith("Roll:"))
                    {
                        string val = temiz.Substring("Roll:".Length).Trim();
                        if (lblRoll != null)
                            lblRoll.Text = "ROLL: " + val + "°";
                    }
                    else if (temiz.StartsWith("Yaw:"))
                    {
                        string val = temiz.Substring("Yaw:".Length).Trim();
                        if (lblYaw != null)
                            lblYaw.Text = "YAW: " + val + "°";
                    }
                    else if (temiz.StartsWith("Irtifa:"))
                    {
                        string val = temiz.Substring("Irtifa:".Length).Trim()
                                         .Replace(" cm", "").Trim();
                        if (lblIrtifa != null)
                            lblIrtifa.Text = val == "-1"
                                ? "İRTİFA: --"
                                : "İRTİFA: " + val + " cm";
                    }
                    else if (temiz.StartsWith("Hiz:"))
                    {
                        string val = temiz.Substring("Hiz:".Length).Trim()
                                          .Replace(" m/s", "").Trim();
                        if (double.TryParse(val,
                            System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out double hizVal))
                        {
                            if (lblHiz != null)
                                lblHiz.Text = $"HIZ: {hizVal:F2} m/s";
                        }
                    }
                    else if (temiz.StartsWith("Batarya:"))
                    {
                        string val = temiz.Substring("Batarya:".Length).Trim()
                                         .Replace(" V", "").Trim();
                        if (lblBatarya != null)
                            lblBatarya.Text = "BATARYA: " + val + " V";
                    }
                }
            }
            catch { }
        }

        private static void UpdateImg(PictureBox pb, string base64)
        {
            try
            {
                if (pb == null || string.IsNullOrEmpty(base64)) return;

                base64 = base64.Trim().Replace("\r", "").Replace("\n", "");
                int mod = base64.Length % 4;
                if (mod != 0)
                    base64 = base64.PadRight(base64.Length + (4 - mod), '=');

                byte[] b = Convert.FromBase64String(base64);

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

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormIHA_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning = false;
            stream?.Close();
            client?.Close();

            if (anaForm != null)
                anaForm.Show();
        }
    }
}