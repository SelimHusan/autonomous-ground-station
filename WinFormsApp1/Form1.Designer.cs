namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            button1 = new Button();
            checkBoxBeniHatirla = new CheckBox();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            label2 = new Label();
            label3 = new Label();
            button2 = new Button();
            panelGiris = new Panel();
            panelSecim = new Panel();
            btnKalibrasyon = new Button();
            btnIHAModu = new Button();
            btnOtomobilModu = new Button();
            panelGiris.SuspendLayout();
            panelSecim.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(8, 20);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı : ";
            // 
            // button1
            // 
            button1.Location = new Point(117, 157);
            button1.Name = "button1";
            button1.Size = new Size(122, 31);
            button1.TabIndex = 1;
            button1.Text = "GİRİŞ Yap";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // checkBoxBeniHatirla
            // 
            checkBoxBeniHatirla.AutoSize = true;
            checkBoxBeniHatirla.BackColor = SystemColors.ActiveCaption;
            checkBoxBeniHatirla.ForeColor = SystemColors.ActiveCaptionText;
            checkBoxBeniHatirla.Location = new Point(117, 109);
            checkBoxBeniHatirla.Name = "checkBoxBeniHatirla";
            checkBoxBeniHatirla.Size = new Size(109, 24);
            checkBoxBeniHatirla.TabIndex = 2;
            checkBoxBeniHatirla.Text = "Beni Hatırla";
            checkBoxBeniHatirla.UseVisualStyleBackColor = false;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(117, 20);
            txtKullaniciAdi.Multiline = true;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(246, 23);
            txtKullaniciAdi.TabIndex = 3;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(117, 68);
            txtSifre.Multiline = true;
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(246, 20);
            txtSifre.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(61, 68);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 5;
            label2.Text = "Şifre : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.DeepSkyBlue;
            label3.Location = new Point(37, 9);
            label3.Name = "label3";
            label3.Size = new Size(543, 62);
            label3.TabIndex = 6;
            label3.Text = "ENGCO STEREO VİSİON";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            button2.Location = new Point(241, 157);
            button2.Name = "button2";
            button2.Size = new Size(122, 31);
            button2.TabIndex = 7;
            button2.Text = "Kayıt Ol ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // panelGiris
            // 
            panelGiris.Controls.Add(txtKullaniciAdi);
            panelGiris.Controls.Add(button2);
            panelGiris.Controls.Add(label1);
            panelGiris.Controls.Add(button1);
            panelGiris.Controls.Add(label2);
            panelGiris.Controls.Add(checkBoxBeniHatirla);
            panelGiris.Controls.Add(txtSifre);
            panelGiris.Location = new Point(114, 152);
            panelGiris.Name = "panelGiris";
            panelGiris.Size = new Size(380, 211);
            panelGiris.TabIndex = 8;
            // 
            // panelSecim
            // 
            panelSecim.Controls.Add(btnKalibrasyon);
            panelSecim.Controls.Add(btnIHAModu);
            panelSecim.Controls.Add(btnOtomobilModu);
            panelSecim.Location = new Point(114, 195);
            panelSecim.Name = "panelSecim";
            panelSecim.Size = new Size(377, 211);
            panelSecim.TabIndex = 9;
            panelSecim.Visible = false;
            // 
            // btnKalibrasyon
            // 
            btnKalibrasyon.Location = new Point(28, 145);
            btnKalibrasyon.Name = "btnKalibrasyon";
            btnKalibrasyon.Size = new Size(335, 34);
            btnKalibrasyon.TabIndex = 2;
            btnKalibrasyon.Text = "Sistem Kalibrasyonu (IP Ayarları)";
            btnKalibrasyon.UseVisualStyleBackColor = true;
            // 
            // btnIHAModu
            // 
            btnIHAModu.Location = new Point(28, 85);
            btnIHAModu.Name = "btnIHAModu";
            btnIHAModu.Size = new Size(335, 36);
            btnIHAModu.TabIndex = 1;
            btnIHAModu.Text = "İHA Kokpit Modu (IMU / Telemetri)";
            btnIHAModu.UseVisualStyleBackColor = true;
            // 
            // btnOtomobilModu
            // 
            btnOtomobilModu.Location = new Point(28, 30);
            btnOtomobilModu.Name = "btnOtomobilModu";
            btnOtomobilModu.Size = new Size(335, 32);
            btnOtomobilModu.TabIndex = 0;
            btnOtomobilModu.Text = "Otomobil Modu (Stereo Vision)";
            btnOtomobilModu.UseVisualStyleBackColor = true;
            btnOtomobilModu.Click += btnOtomobilModu_Click;
            // 
            // Form1
            // 
            AcceptButton = button1;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(736, 533);
            Controls.Add(panelSecim);
            Controls.Add(panelGiris);
            Controls.Add(label3);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistem Kalibrasyonu (IP Ayarları)";
            Load += Form1_Load;
            panelGiris.ResumeLayout(false);
            panelGiris.PerformLayout();
            panelSecim.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private CheckBox checkBoxBeniHatirla;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Label label2;
        private Label label3;
        private Button button2;
        private Panel panelGiris;
        private Panel panelSecim;
        private Button btnKalibrasyon;
        private Button btnIHAModu;
        private Button btnOtomobilModu;
    }
}
