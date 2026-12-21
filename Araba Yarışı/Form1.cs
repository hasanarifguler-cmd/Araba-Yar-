using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.Security.Cryptography.X509Certificates;

namespace Araba_Yarışı
{
    public partial class Form1 : Form
    {
        SoundPlayer starSound = new SoundPlayer(Properties.Resources.star2);
       

        GirisForm girisForm = new GirisForm();

        SoundPlayer crashSound = new SoundPlayer(Properties.Resources.carCrash);
        

        int[] seritler = { 50, 75,100,125, 150,175, 200,225, 250,275, 300,325, 350,375, 400 };
        int toplananYildiz = 0;
        int kazanilanPuan = 0;
        int yolHizi = 5;

        double anaAracHizi = 5;
        double aracHizi = 5;
        double yildizHizi = 5;

        bool sagYon = false;
        bool solYon = false;



        Random rnd = new Random();

        public void OyunuBaslat()
        {
            btn_OyunBasla.Enabled = false;
            btn_CikisYap.Enabled = false;
            pictureBox_Carpma.Visible = false;

            toplananYildiz = 0;

            yildizHizi = 5;

            kazanilanPuan = 0;
            yolHizi = 15;
            aracHizi = 5;

            sagYon = false;
            solYon = false;

            anaAracHizi = 10;

            pictureBox_Carpma.Left = 165;
            pictureBox_Carpma.Top = 294;

            AnaAraba.Left = 160;
            AnaAraba.Top = 300;

            Araba1.Left = 30;
            Araba1.Top = 50;

            Araba2.Left = 320;
            Araba2.Top = 50;

            lbl_toplananYildiz.Text = "0";
        
            SesAc();
            timer1.Start();

        }
        public Form1()
        {
            InitializeComponent();
        }
        public Form1(Image secilenAraba)
        {
            InitializeComponent();

            AnaAraba.Image = secilenAraba;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 16;
            starSound.LoadAsync();
            crashSound.LoadAsync();

        }
        private void SesAc()
        {

            try
            {

                if (AnaAraba.Bounds.IntersectsWith(Araba1.Bounds) || AnaAraba.Bounds.IntersectsWith(Araba2.Bounds))
                {
                    

                    crashSound.Play();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }

        }


        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            kazanilanPuan++;
            lbl_Puan.Text = kazanilanPuan.ToString();

            pictureBox_yol.Top += yolHizi;
            if (pictureBox_yol.Top > 250) { pictureBox_yol.Top = -300; }

            if (solYon)
            {
                AnaAraba.Left -= Convert.ToInt32(anaAracHizi);

            }
            if (sagYon)
            {
                AnaAraba.Left += Convert.ToInt32(anaAracHizi);

            }

            if (AnaAraba.Left < 3) { solYon = false; }
            else if (AnaAraba.Left + AnaAraba.Width > 510) { sagYon = false; }

            Araba1.Top += Convert.ToInt32(aracHizi);
            Araba2.Top += Convert.ToInt32(aracHizi);
            Yildiz.Top += Convert.ToInt32(yildizHizi);
            if (Araba1.Top >= panel1.Height)
            {
                Araba1Degistir();

            }
            if (Araba2.Top >= panel1.Height)
            {
                Araba2Degistir();

            }
            if (Yildiz.Top >= panel1.Height) { YildizYenile(); }


            if (AnaAraba.Bounds.IntersectsWith(Araba1.Bounds) || AnaAraba.Bounds.IntersectsWith(Araba2.Bounds))
            {
                SesAc();
                OyunBitir();

            }



            if (AnaAraba.Bounds.IntersectsWith(Yildiz.Bounds))
            {
                kazanilanPuan += 100;
                YildizTopla();
                YildizYenile();
            }
            aracHizi = aracHizi + 0.003;
            yildizHizi = yildizHizi + 0.003;
        }
        
        
        private void YildizTopla()
        {

            toplananYildiz++;
            lbl_toplananYildiz.Text = toplananYildiz.ToString();
            

            starSound.Play();

        }
        private void YildizYenile()
        {
            Yildiz.Visible = false;
            int randomX = seritler[rnd.Next(0, seritler.Length - 1)];
            Yildiz.Location = new Point(randomX, -250);

            while (Yildiz.Bounds.IntersectsWith(Araba1.Bounds) || Yildiz.Bounds.IntersectsWith(Araba2.Bounds))
            {
                int random2X = seritler[rnd.Next(0, seritler.Length - 1)];
                Yildiz.Location = new Point(random2X, Yildiz.Location.Y);


                int minGuvenliMesafe = 30;
                Rectangle yildizGuvenliAlan = new Rectangle(Yildiz.Left - minGuvenliMesafe, Yildiz.Top - minGuvenliMesafe, Yildiz.Width + (2 * minGuvenliMesafe), Yildiz.Height + (2 * minGuvenliMesafe));

                if (Araba1.Bounds.IntersectsWith(yildizGuvenliAlan))
                {
                    int random3X = seritler[rnd.Next(0, seritler.Length)];
                    Yildiz.Location = new Point(random3X, Yildiz.Location.Y);
                }
                if (Araba2.Bounds.IntersectsWith(yildizGuvenliAlan))
                {
                    int random4X = seritler[rnd.Next(0, seritler.Length)];
                    Yildiz.Location = new Point(random4X, Yildiz.Location.Y);
                }


            }
            

            Yildiz.Visible = true;
        }
        public void Araba1Degistir()
        {
            int sira = rnd.Next(1, 7);
            Araba1.Left = rnd.Next(40, 200);
            Araba1.Top = rnd.Next(20, 100) * -1;


            while (Araba1.Bounds.IntersectsWith(Yildiz.Bounds))
            {
                Araba1.Left = rnd.Next(40, 200);

                int minGuveliMesafe = 30;
                Rectangle araba1GuvenliAlan = new Rectangle(Araba1.Left - minGuveliMesafe, Araba1.Top - minGuveliMesafe, Araba1.Width + (2 * minGuveliMesafe), Araba1.Height + (2 * minGuveliMesafe));
                if (Yildiz.Bounds.IntersectsWith(araba1GuvenliAlan))
                {
                    Araba1.Left = rnd.Next(40, 200);
                }
            }
            switch (sira)
            {
                case 1:
                    Araba1.Image = Properties.Resources.araba1;
                    break;
                case 2:
                    Araba1.Image = Properties.Resources.araba2;
                    break;
                case 3:
                    Araba1.Image = Properties.Resources.araba3;
                    break;
                case 4:
                    Araba1.Image = Properties.Resources.araba4;
                    break;
                case 5:
                    Araba1.Image = Properties.Resources.araba5;
                    break;
                case 6:
                    Araba1.Image = Properties.Resources.araba6;
                    break;
                case 7:
                    Araba1.Image = Properties.Resources.araba7;
                    break;
            }
            ;
        }
        public void Araba2Degistir()
        {
            int sira = rnd.Next(1, 7);
            Araba2.Left = rnd.Next(250, 400);
            Araba2.Top = rnd.Next(20, 100) * -1;


            while (Araba2.Bounds.IntersectsWith(Yildiz.Bounds))
            {
                Araba2.Left = rnd.Next(250, 400);

                int minGuveliMesafe = 30;
                Rectangle araba2GuvenliAlan = new Rectangle(Araba2.Left - minGuveliMesafe, Araba2.Top - minGuveliMesafe, Araba2.Width + (2 * minGuveliMesafe), Araba2.Height + (2 * minGuveliMesafe));
                if (Yildiz.Bounds.IntersectsWith(araba2GuvenliAlan))
                {
                    Araba2.Left = rnd.Next(250, 400);
                }
            }
            switch (sira)
            {
                case 1:
                    Araba2.Image = Properties.Resources.araba1;
                    break;
                case 2:
                    Araba2.Image = Properties.Resources.araba2;
                    break;
                case 3:
                    Araba2.Image = Properties.Resources.araba3;
                    break;
                case 4:
                    Araba2.Image = Properties.Resources.araba4;
                    break;
                case 5:
                    Araba2.Image = Properties.Resources.araba5;
                    break;
                case 6:
                    Araba2.Image = Properties.Resources.araba6;
                    break;
                case 7:
                    Araba2.Image = Properties.Resources.araba7;
                    break;
            }
            
        }
        

        public void OyunBitir()
        {
            timer1.Stop();
          
            if (kazanilanPuan > Convert.ToInt32(Settings1.Default.YuksekSkor.ToString()))
            {
                Settings1.Default.YuksekSkor = kazanilanPuan.ToString(); ;
            }

            if (AnaAraba.Bounds.IntersectsWith(Araba1.Bounds))
            {
                Rectangle kesisimAlani1 = Rectangle.Intersect(AnaAraba.Bounds, Araba1.Bounds);
                kesisimAlani1.Width = 35;
                kesisimAlani1.Height = 35;
                pictureBox_Carpma.Bounds = kesisimAlani1;

            }
            else if (AnaAraba.Bounds.IntersectsWith(Araba2.Bounds))
            {
                Rectangle kesisimAlani2 = Rectangle.Intersect(AnaAraba.Bounds, Araba2.Bounds);
                kesisimAlani2.Width = 35;
                kesisimAlani2.Height = 35;
                pictureBox_Carpma.Bounds = kesisimAlani2;
            }

            pictureBox_Carpma.Visible = true;
            pictureBox_Carpma.BringToFront();
            pictureBox_Carpma.BackColor = Color.Transparent;

            btn_OyunBasla.Enabled = true;
            btn_CikisYap.Enabled = true;

            lbl_YuksekSkor.Text = Settings1.Default.YuksekSkor;

        }



        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right && AnaAraba.Left + AnaAraba.Width + 3 < panel1.Width) { sagYon = true; }
            if (e.KeyCode == Keys.Left && AnaAraba.Left > 3) { solYon = true; }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right) { sagYon = false; }
            if (e.KeyCode == Keys.Left) { solYon = false; }
        }

        private void btn_OyunBasla_Click(object sender, EventArgs e)
        {
            OyunuBaslat();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Puan_Click(object sender, EventArgs e)
        {

        }

        private void btn_CikisYap_Click(object sender, EventArgs e)
        {
            this.Hide();
            girisForm.Show();
            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            Application.Exit();
        }
    }
}
