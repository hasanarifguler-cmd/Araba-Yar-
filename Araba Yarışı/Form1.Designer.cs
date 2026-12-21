namespace Araba_Yarışı
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.Yildiz = new System.Windows.Forms.PictureBox();
            this.pictureBox_Carpma = new System.Windows.Forms.PictureBox();
            this.AnaAraba = new System.Windows.Forms.PictureBox();
            this.Araba2 = new System.Windows.Forms.PictureBox();
            this.Araba1 = new System.Windows.Forms.PictureBox();
            this.pictureBox_yol = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Puan = new System.Windows.Forms.Label();
            this.btn_OyunBasla = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_YuksekSkor = new System.Windows.Forms.Label();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btn_CikisYap = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_toplananYildiz = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Yildiz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Carpma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AnaAraba)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Araba2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Araba1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_yol)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.Yildiz);
            this.panel1.Controls.Add(this.pictureBox_Carpma);
            this.panel1.Controls.Add(this.AnaAraba);
            this.panel1.Controls.Add(this.Araba2);
            this.panel1.Controls.Add(this.Araba1);
            this.panel1.Controls.Add(this.pictureBox_yol);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(507, 523);
            this.panel1.TabIndex = 0;
            // 
            // Yildiz
            // 
            this.Yildiz.BackColor = System.Drawing.Color.Transparent;
            this.Yildiz.Image = ((System.Drawing.Image)(resources.GetObject("Yildiz.Image")));
            this.Yildiz.InitialImage = ((System.Drawing.Image)(resources.GetObject("Yildiz.InitialImage")));
            this.Yildiz.Location = new System.Drawing.Point(237, 107);
            this.Yildiz.Name = "Yildiz";
            this.Yildiz.Size = new System.Drawing.Size(36, 36);
            this.Yildiz.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Yildiz.TabIndex = 2;
            this.Yildiz.TabStop = false;
            // 
            // pictureBox_Carpma
            // 
            this.pictureBox_Carpma.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Carpma.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Carpma.Image")));
            this.pictureBox_Carpma.Location = new System.Drawing.Point(340, 310);
            this.pictureBox_Carpma.Name = "pictureBox_Carpma";
            this.pictureBox_Carpma.Size = new System.Drawing.Size(41, 42);
            this.pictureBox_Carpma.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_Carpma.TabIndex = 2;
            this.pictureBox_Carpma.TabStop = false;
            this.pictureBox_Carpma.Visible = false;
            // 
            // AnaAraba
            // 
            this.AnaAraba.BackColor = System.Drawing.Color.Transparent;
            this.AnaAraba.Image = ((System.Drawing.Image)(resources.GetObject("AnaAraba.Image")));
            this.AnaAraba.Location = new System.Drawing.Point(235, 332);
            this.AnaAraba.Name = "AnaAraba";
            this.AnaAraba.Size = new System.Drawing.Size(69, 134);
            this.AnaAraba.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AnaAraba.TabIndex = 1;
            this.AnaAraba.TabStop = false;
            this.AnaAraba.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // Araba2
            // 
            this.Araba2.BackColor = System.Drawing.Color.Transparent;
            this.Araba2.Image = ((System.Drawing.Image)(resources.GetObject("Araba2.Image")));
            this.Araba2.Location = new System.Drawing.Point(327, 63);
            this.Araba2.Name = "Araba2";
            this.Araba2.Size = new System.Drawing.Size(69, 134);
            this.Araba2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Araba2.TabIndex = 1;
            this.Araba2.TabStop = false;
            // 
            // Araba1
            // 
            this.Araba1.BackColor = System.Drawing.Color.Transparent;
            this.Araba1.Image = ((System.Drawing.Image)(resources.GetObject("Araba1.Image")));
            this.Araba1.Location = new System.Drawing.Point(105, 63);
            this.Araba1.Name = "Araba1";
            this.Araba1.Size = new System.Drawing.Size(69, 134);
            this.Araba1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Araba1.TabIndex = 1;
            this.Araba1.TabStop = false;
            // 
            // pictureBox_yol
            // 
            this.pictureBox_yol.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_yol.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_yol.Image")));
            this.pictureBox_yol.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox_yol.InitialImage")));
            this.pictureBox_yol.Location = new System.Drawing.Point(5, -252);
            this.pictureBox_yol.Name = "pictureBox_yol";
            this.pictureBox_yol.Size = new System.Drawing.Size(513, 775);
            this.pictureBox_yol.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_yol.TabIndex = 0;
            this.pictureBox_yol.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(357, 561);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = " Puan  :";
            // 
            // lbl_Puan
            // 
            this.lbl_Puan.AutoSize = true;
            this.lbl_Puan.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_Puan.Location = new System.Drawing.Point(461, 561);
            this.lbl_Puan.Name = "lbl_Puan";
            this.lbl_Puan.Size = new System.Drawing.Size(27, 30);
            this.lbl_Puan.TabIndex = 1;
            this.lbl_Puan.Text = "0";
            this.lbl_Puan.Click += new System.EventHandler(this.lbl_Puan_Click);
            // 
            // btn_OyunBasla
            // 
            this.btn_OyunBasla.BackColor = System.Drawing.Color.White;
            this.btn_OyunBasla.Font = new System.Drawing.Font("Arial", 19.69811F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_OyunBasla.Location = new System.Drawing.Point(73, 669);
            this.btn_OyunBasla.Name = "btn_OyunBasla";
            this.btn_OyunBasla.Size = new System.Drawing.Size(345, 48);
            this.btn_OyunBasla.TabIndex = 0;
            this.btn_OyunBasla.Text = "Oyunu Başlat";
            this.btn_OyunBasla.UseVisualStyleBackColor = false;
            this.btn_OyunBasla.Click += new System.EventHandler(this.btn_OyunBasla_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(7, 561);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(231, 30);
            this.label2.TabIndex = 1;
            this.label2.Text = " En Yüksek Skor  :";
            // 
            // lbl_YuksekSkor
            // 
            this.lbl_YuksekSkor.AutoSize = true;
            this.lbl_YuksekSkor.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_YuksekSkor.Location = new System.Drawing.Point(258, 561);
            this.lbl_YuksekSkor.Name = "lbl_YuksekSkor";
            this.lbl_YuksekSkor.Size = new System.Drawing.Size(27, 30);
            this.lbl_YuksekSkor.TabIndex = 1;
            this.lbl_YuksekSkor.Text = "0";
            this.lbl_YuksekSkor.Click += new System.EventHandler(this.label3_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.MidnightBlue;
            this.ımageList1.Images.SetKeyName(0, "5844.jpg");
            // 
            // btn_CikisYap
            // 
            this.btn_CikisYap.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_CikisYap.ImageIndex = 0;
            this.btn_CikisYap.ImageList = this.ımageList1;
            this.btn_CikisYap.Location = new System.Drawing.Point(437, 669);
            this.btn_CikisYap.Name = "btn_CikisYap";
            this.btn_CikisYap.Size = new System.Drawing.Size(93, 43);
            this.btn_CikisYap.TabIndex = 2;
            this.btn_CikisYap.UseVisualStyleBackColor = false;
            this.btn_CikisYap.Click += new System.EventHandler(this.btn_CikisYap_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(134, 617);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(208, 30);
            this.label3.TabIndex = 7;
            this.label3.Text = "Toplanan Yıldız :";
            // 
            // lbl_toplananYildiz
            // 
            this.lbl_toplananYildiz.AutoSize = true;
            this.lbl_toplananYildiz.Font = new System.Drawing.Font("Arial", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_toplananYildiz.Location = new System.Drawing.Point(357, 617);
            this.lbl_toplananYildiz.Name = "lbl_toplananYildiz";
            this.lbl_toplananYildiz.Size = new System.Drawing.Size(27, 30);
            this.lbl_toplananYildiz.TabIndex = 7;
            this.lbl_toplananYildiz.Text = "0";
            this.lbl_toplananYildiz.Click += new System.EventHandler(this.label4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(542, 729);
            this.Controls.Add(this.lbl_toplananYildiz);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_CikisYap);
            this.Controls.Add(this.btn_OyunBasla);
            this.Controls.Add(this.lbl_YuksekSkor);
            this.Controls.Add(this.lbl_Puan);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Yildiz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Carpma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AnaAraba)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Araba2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Araba1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_yol)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox_yol;
        private System.Windows.Forms.PictureBox Araba2;
        private System.Windows.Forms.PictureBox Araba1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_Puan;
        private System.Windows.Forms.Button btn_OyunBasla;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox pictureBox_Carpma;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_YuksekSkor;
        private System.Windows.Forms.PictureBox Yildiz;
        internal System.Windows.Forms.PictureBox AnaAraba;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.Button btn_CikisYap;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_toplananYildiz;
    }
}

