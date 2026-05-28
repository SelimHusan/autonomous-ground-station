namespace WinFormsApp1
{
    partial class FormOtomobil
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormOtomobil));
            pbDireksiyon = new PictureBox();
            pbSolKamera = new PictureBox();
            pbSagKamera = new PictureBox();
            lblKomut = new Label();
            lblSicaklik = new Label();
            rtbSensorVeri = new RichTextBox();
            btnGeriDon = new Button();
            lblStatusLed = new Label();
            ((System.ComponentModel.ISupportInitialize)pbDireksiyon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbSolKamera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbSagKamera).BeginInit();
            SuspendLayout();
            // 
            // pbDireksiyon
            // 
            pbDireksiyon.BackColor = Color.Transparent;
            pbDireksiyon.Image = (Image)resources.GetObject("pbDireksiyon.Image");
            pbDireksiyon.Location = new Point(300, 74);
            pbDireksiyon.Name = "pbDireksiyon";
            pbDireksiyon.Size = new Size(241, 263);
            pbDireksiyon.SizeMode = PictureBoxSizeMode.Zoom;
            pbDireksiyon.TabIndex = 0;
            pbDireksiyon.TabStop = false;
            // 
            // pbSolKamera
            // 
            pbSolKamera.Location = new Point(12, 23);
            pbSolKamera.Name = "pbSolKamera";
            pbSolKamera.Size = new Size(194, 208);
            pbSolKamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbSolKamera.TabIndex = 1;
            pbSolKamera.TabStop = false;
            // 
            // pbSagKamera
            // 
            pbSagKamera.Location = new Point(667, 23);
            pbSagKamera.Name = "pbSagKamera";
            pbSagKamera.Size = new Size(194, 208);
            pbSagKamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbSagKamera.TabIndex = 2;
            pbSagKamera.TabStop = false;
            // 
            // lblKomut
            // 
            lblKomut.AutoSize = true;
            lblKomut.BackColor = SystemColors.Control;
            lblKomut.Font = new Font("Segoe UI", 18F);
            lblKomut.ForeColor = Color.MidnightBlue;
            lblKomut.Location = new Point(121, 419);
            lblKomut.Name = "lblKomut";
            lblKomut.Size = new Size(420, 41);
            lblKomut.TabIndex = 3;
            lblKomut.Text = "OTONOM SİSTEM BEKLEMEDE";
            lblKomut.TextAlign = ContentAlignment.TopRight;
            // 
            // lblSicaklik
            // 
            lblSicaklik.AutoSize = true;
            lblSicaklik.Location = new Point(12, 305);
            lblSicaklik.Name = "lblSicaklik";
            lblSicaklik.Size = new Size(124, 20);
            lblSicaklik.TabIndex = 4;
            lblSicaklik.Text = "Pi 5 Sıcaklık: -- °C";
            lblSicaklik.Click += lblSicaklik_Click;
            // 
            // rtbSensorVeri
            // 
            rtbSensorVeri.Location = new Point(577, 266);
            rtbSensorVeri.Name = "rtbSensorVeri";
            rtbSensorVeri.Size = new Size(284, 139);
            rtbSensorVeri.TabIndex = 5;
            rtbSensorVeri.Text = "";
            // 
            // btnGeriDon
            // 
            btnGeriDon.Location = new Point(12, 447);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(94, 29);
            btnGeriDon.TabIndex = 6;
            btnGeriDon.Text = "Ana Menü";
            btnGeriDon.UseVisualStyleBackColor = true;
            // 
            // lblStatusLed
            // 
            lblStatusLed.AutoSize = true;
            lblStatusLed.ForeColor = Color.Crimson;
            lblStatusLed.Location = new Point(637, 459);
            lblStatusLed.Name = "lblStatusLed";
            lblStatusLed.Size = new Size(122, 20);
            lblStatusLed.TabIndex = 7;
            lblStatusLed.Text = "● BAĞLANTI YOK";
            // 
            // FormOtomobil
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            ClientSize = new Size(873, 488);
            Controls.Add(lblStatusLed);
            Controls.Add(btnGeriDon);
            Controls.Add(rtbSensorVeri);
            Controls.Add(lblSicaklik);
            Controls.Add(lblKomut);
            Controls.Add(pbSagKamera);
            Controls.Add(pbSolKamera);
            Controls.Add(pbDireksiyon);
            ForeColor = Color.Indigo;
            Name = "FormOtomobil";
            Text = "FormOtomobil";
            Load += FormOtomobil_Load;
            ((System.ComponentModel.ISupportInitialize)pbDireksiyon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbSolKamera).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbSagKamera).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbDireksiyon;
        private PictureBox pbSolKamera;
        private PictureBox pbSagKamera;
        private Label lblKomut;
        private Label lblSicaklik;
        private RichTextBox rtbSensorVeri;
        private Button btnGeriDon;
        private Label lblStatusLed;
    }
}