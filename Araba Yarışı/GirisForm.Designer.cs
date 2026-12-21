namespace Araba_Yarışı
{
    partial class GirisForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GirisForm));
            this.btn_OyunBaslat = new System.Windows.Forms.Button();
            this.btn_AracGozAt = new System.Windows.Forms.Button();
            this.btn_Bilgi = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_OyunBaslat
            // 
            this.btn_OyunBaslat.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_OyunBaslat.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_OyunBaslat.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_OyunBaslat.Location = new System.Drawing.Point(120, 454);
            this.btn_OyunBaslat.Name = "btn_OyunBaslat";
            this.btn_OyunBaslat.Size = new System.Drawing.Size(288, 45);
            this.btn_OyunBaslat.TabIndex = 2;
            this.btn_OyunBaslat.Text = "OYUNU BAŞLAT";
            this.btn_OyunBaslat.UseVisualStyleBackColor = false;
            this.btn_OyunBaslat.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_AracGozAt
            // 
            this.btn_AracGozAt.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_AracGozAt.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_AracGozAt.Location = new System.Drawing.Point(120, 537);
            this.btn_AracGozAt.Name = "btn_AracGozAt";
            this.btn_AracGozAt.Size = new System.Drawing.Size(288, 42);
            this.btn_AracGozAt.TabIndex = 2;
            this.btn_AracGozAt.Text = "ARAÇLARA GÖZ AT\r\n\r\n";
            this.btn_AracGozAt.UseVisualStyleBackColor = false;
            this.btn_AracGozAt.Click += new System.EventHandler(this.btn_AracGozAt_Click);
            // 
            // btn_Bilgi
            // 
            this.btn_Bilgi.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_Bilgi.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Bilgi.Location = new System.Drawing.Point(120, 614);
            this.btn_Bilgi.Name = "btn_Bilgi";
            this.btn_Bilgi.Size = new System.Drawing.Size(288, 42);
            this.btn_Bilgi.TabIndex = 2;
            this.btn_Bilgi.Text = "BİLGİ";
            this.btn_Bilgi.UseVisualStyleBackColor = false;
            this.btn_Bilgi.Click += new System.EventHandler(this.btn_Bilgi_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(539, 428);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // GirisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(542, 683);
            this.Controls.Add(this.btn_Bilgi);
            this.Controls.Add(this.btn_AracGozAt);
            this.Controls.Add(this.btn_OyunBaslat);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "GirisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GirisForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GirisForm_FormClosing);
            this.Load += new System.EventHandler(this.GirisForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_OyunBaslat;
        private System.Windows.Forms.Button btn_AracGozAt;
        private System.Windows.Forms.Button btn_Bilgi;
    }
}