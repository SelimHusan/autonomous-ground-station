namespace WinFormsApp1
{
    partial class Form2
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
            button1 = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            rtbSensorVeri = new RichTextBox();
            pbSolKamera = new PictureBox();
            pbSagKamera = new PictureBox();
            pbIslemGormus = new PictureBox();
            pbNoktaBulutu = new PictureBox();
            lblSicaklik = new Label();
            lblKomut = new Label();
            btnAnaMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)pbSolKamera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbSagKamera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbIslemGormus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbNoktaBulutu).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(259, 32);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "BAĞLAN";
            button1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 32);
            label1.Name = "label1";
            label1.Size = new Size(28, 20);
            label1.TabIndex = 1;
            label1.Text = "IP :";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(46, 32);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(197, 27);
            textBox1.TabIndex = 2;
            // 
            // rtbSensorVeri
            // 
            rtbSensorVeri.Location = new Point(12, 90);
            rtbSensorVeri.Name = "rtbSensorVeri";
            rtbSensorVeri.Size = new Size(341, 281);
            rtbSensorVeri.TabIndex = 3;
            rtbSensorVeri.Text = "";
            // 
            // pbSolKamera
            // 
            pbSolKamera.Location = new Point(363, 90);
            pbSolKamera.Name = "pbSolKamera";
            pbSolKamera.Size = new Size(115, 91);
            pbSolKamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbSolKamera.TabIndex = 4;
            pbSolKamera.TabStop = false;
            // 
            // pbSagKamera
            // 
            pbSagKamera.Location = new Point(509, 90);
            pbSagKamera.Name = "pbSagKamera";
            pbSagKamera.Size = new Size(115, 91);
            pbSagKamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbSagKamera.TabIndex = 5;
            pbSagKamera.TabStop = false;
            // 
            // pbIslemGormus
            // 
            pbIslemGormus.Location = new Point(362, 205);
            pbIslemGormus.Name = "pbIslemGormus";
            pbIslemGormus.Size = new Size(381, 340);
            pbIslemGormus.SizeMode = PictureBoxSizeMode.Zoom;
            pbIslemGormus.TabIndex = 6;
            pbIslemGormus.TabStop = false;
            // 
            // pbNoktaBulutu
            // 
            pbNoktaBulutu.Location = new Point(749, 205);
            pbNoktaBulutu.Name = "pbNoktaBulutu";
            pbNoktaBulutu.Size = new Size(383, 340);
            pbNoktaBulutu.SizeMode = PictureBoxSizeMode.Zoom;
            pbNoktaBulutu.TabIndex = 7;
            pbNoktaBulutu.TabStop = false;
            // 
            // lblSicaklik
            // 
            lblSicaklik.AutoSize = true;
            lblSicaklik.Location = new Point(359, 36);
            lblSicaklik.Name = "lblSicaklik";
            lblSicaklik.Size = new Size(69, 20);
            lblSicaklik.TabIndex = 8;
            lblSicaklik.Text = "Sıcaklık : ";
            // 
            // lblKomut
            // 
            lblKomut.AutoSize = true;
            lblKomut.ForeColor = Color.Red;
            lblKomut.Location = new Point(496, 36);
            lblKomut.Name = "lblKomut";
            lblKomut.Size = new Size(49, 20);
            lblKomut.TabIndex = 9;
            lblKomut.Text = "UYARI";
            lblKomut.Click += lblKomut_Click;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.Location = new Point(12, 468);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(150, 38);
            btnAnaMenu.TabIndex = 10;
            btnAnaMenu.Text = "Ana Menüye Dön";
            btnAnaMenu.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(1144, 583);
            Controls.Add(btnAnaMenu);
            Controls.Add(lblKomut);
            Controls.Add(lblSicaklik);
            Controls.Add(pbNoktaBulutu);
            Controls.Add(pbIslemGormus);
            Controls.Add(pbSagKamera);
            Controls.Add(pbSolKamera);
            Controls.Add(rtbSensorVeri);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form2";
            Text = "ÖLÇÜM VERİLERİ";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pbSolKamera).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbSagKamera).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbIslemGormus).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbNoktaBulutu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox textBox1;
        private RichTextBox rtbSensorVeri;
        private PictureBox pbSolKamera;
        private PictureBox pbSagKamera;
        private PictureBox pbIslemGormus;
        private PictureBox pbNoktaBulutu;
        private Label lblSicaklik;
        private Label lblKomut;
        private Button btnAnaMenu;
    }
}