namespace WinFormsApp1
{
    partial class FormIHA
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
            pbIhaKamera = new PictureBox();
            lblIrtifa = new Label();
            lblHiz = new Label();
            lblBatarya = new Label();
            lblPitch = new Label();
            lblRoll = new Label();
            lblYaw = new Label();
            rtbGpsVeri = new RichTextBox();
            btnGeriDon = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pbIhaKamera).BeginInit();
            SuspendLayout();
            // 
            // pbIhaKamera
            // 
            pbIhaKamera.Location = new Point(137, 12);
            pbIhaKamera.Name = "pbIhaKamera";
            pbIhaKamera.Size = new Size(583, 357);
            pbIhaKamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbIhaKamera.TabIndex = 0;
            pbIhaKamera.TabStop = false;
            // 
            // lblIrtifa
            // 
            lblIrtifa.AutoSize = true;
            lblIrtifa.ForeColor = Color.Cyan;
            lblIrtifa.Location = new Point(12, 404);
            lblIrtifa.Name = "lblIrtifa";
            lblIrtifa.Size = new Size(85, 20);
            lblIrtifa.TabIndex = 1;
            lblIrtifa.Text = "İRTİFA: -- m";
            // 
            // lblHiz
            // 
            lblHiz.AutoSize = true;
            lblHiz.ForeColor = Color.Cyan;
            lblHiz.Location = new Point(12, 441);
            lblHiz.Name = "lblHiz";
            lblHiz.Size = new Size(90, 20);
            lblHiz.TabIndex = 2;
            lblHiz.Text = "HIZ: -- km/h";
            // 
            // lblBatarya
            // 
            lblBatarya.AutoSize = true;
            lblBatarya.ForeColor = Color.Cyan;
            lblBatarya.Location = new Point(177, 404);
            lblBatarya.Name = "lblBatarya";
            lblBatarya.Size = new Size(101, 20);
            lblBatarya.TabIndex = 3;
            lblBatarya.Text = "BATARYA: %--";
            // 
            // lblPitch
            // 
            lblPitch.AutoSize = true;
            lblPitch.ForeColor = Color.Cyan;
            lblPitch.Location = new Point(177, 441);
            lblPitch.Name = "lblPitch";
            lblPitch.Size = new Size(73, 20);
            lblPitch.TabIndex = 4;
            lblPitch.Text = "PITCH: --°";
            // 
            // lblRoll
            // 
            lblRoll.AutoSize = true;
            lblRoll.ForeColor = Color.Cyan;
            lblRoll.Location = new Point(360, 404);
            lblRoll.Name = "lblRoll";
            lblRoll.Size = new Size(68, 20);
            lblRoll.TabIndex = 5;
            lblRoll.Text = "ROLL: --°";
            // 
            // lblYaw
            // 
            lblYaw.AutoSize = true;
            lblYaw.ForeColor = Color.Cyan;
            lblYaw.Location = new Point(360, 441);
            lblYaw.Name = "lblYaw";
            lblYaw.Size = new Size(64, 20);
            lblYaw.TabIndex = 6;
            lblYaw.Text = "YAW: --°";
            // 
            // rtbGpsVeri
            // 
            rtbGpsVeri.Location = new Point(471, 401);
            rtbGpsVeri.Name = "rtbGpsVeri";
            rtbGpsVeri.Size = new Size(355, 119);
            rtbGpsVeri.TabIndex = 7;
            rtbGpsVeri.Text = "";
            // 
            // btnGeriDon
            // 
            btnGeriDon.Location = new Point(12, 491);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(164, 29);
            btnGeriDon.TabIndex = 8;
            btnGeriDon.Text = "ANA MENÜYE DÖN";
            btnGeriDon.UseVisualStyleBackColor = true;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.LawnGreen;
            label1.Location = new Point(471, 378);
            label1.Name = "label1";
            label1.Size = new Size(28, 20);
            label1.TabIndex = 9;
            label1.Text = "aci";
         
            // 
            // FormIHA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(848, 532);
            Controls.Add(label1);
            Controls.Add(btnGeriDon);
            Controls.Add(rtbGpsVeri);
            Controls.Add(lblYaw);
            Controls.Add(lblRoll);
            Controls.Add(lblPitch);
            Controls.Add(lblBatarya);
            Controls.Add(lblHiz);
            Controls.Add(lblIrtifa);
            Controls.Add(pbIhaKamera);
            Name = "FormIHA";
            Text = "ENGCO - İHA KOKPİT MODU";
            Load += FormIHA_Load;
            ((System.ComponentModel.ISupportInitialize)pbIhaKamera).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbIhaKamera;
        private Label lblIrtifa;
        private Label lblHiz;
        private Label lblBatarya;
        private Label lblPitch;
        private Label lblRoll;
        private Label lblYaw;
        private RichTextBox rtbGpsVeri;
        private Button btnGeriDon;
        private Label label1;
    }
}