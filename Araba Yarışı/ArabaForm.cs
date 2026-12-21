using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Araba_Yarışı
{
    public partial class ArabaForm : Form
    {
        Image secilenAraba;
        public ArabaForm()
        {
            InitializeComponent();
        }

       

        private void ArabaForm_Load(object sender, EventArgs e)
        {
            pictureBox_araba1.Image = Properties.Resources.araba1;            
            pictureBox_araba2.Image = Properties.Resources.araba2;
            pictureBox_araba3.Image = Properties.Resources.araba3;
            pictureBox_araba4.Image = Properties.Resources.araba4;
            pictureBox_araba5.Image = Properties.Resources.araba5;
            pictureBox_araba6.Image = Properties.Resources.araba6;
            pictureBox_araba7.Image = Properties.Resources.araba7;
        }

        private void ArabaDegistir_Click(object sender, EventArgs e)
        {
            GirisForm form1 = new GirisForm(secilenAraba);
            MessageBox.Show("Araba Değiştirildi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private void pictureBox_araba5_Click(object sender, EventArgs e)
        {
            secilenAraba = pictureBox_araba5.Image;
        }

        private void pictureBox_araba1_Click(object sender, EventArgs e)
        {
            secilenAraba = pictureBox_araba1.Image;
           
        }

        private void pictureBox_araba2_Click(object sender, EventArgs e)
        {
            secilenAraba = pictureBox_araba2.Image;
        }

        private void pictureBox_araba3_Click(object sender, EventArgs e)
        {
            secilenAraba = pictureBox_araba3.Image;

        }

        private void pictureBox_araba6_Click(object sender, EventArgs e)
        {
            secilenAraba = pictureBox_araba6.Image;
        }

        private void pictureBox_araba7_Click(object sender, EventArgs e)
        {
            secilenAraba = pictureBox_araba7.Image;
        }

        private void pictureBox_araba4_Click(object sender, EventArgs e)
        {
            secilenAraba = pictureBox_araba4.Image;
        }

        private void btn_Cikis_Click(object sender, EventArgs e)
        {
            this.Hide();

            GirisForm girisForm = new GirisForm(secilenAraba);
            girisForm.Show();
        }

        private void pictureBox_araba1_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox_araba1.BackColor = Color.Gray;

            pictureBox_araba2.BackColor = Color.MidnightBlue;
            pictureBox_araba3.BackColor = Color.MidnightBlue;
            pictureBox_araba4.BackColor = Color.MidnightBlue;
            pictureBox_araba5.BackColor = Color.MidnightBlue;
            pictureBox_araba6.BackColor = Color.MidnightBlue;
            pictureBox_araba7.BackColor = Color.MidnightBlue;
        }

        private void pictureBox_araba2_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox_araba2.BackColor = Color.Gray;

            pictureBox_araba1.BackColor = Color.MidnightBlue;           
            pictureBox_araba3.BackColor = Color.MidnightBlue;
            pictureBox_araba4.BackColor = Color.MidnightBlue;
            pictureBox_araba5.BackColor = Color.MidnightBlue;
            pictureBox_araba6.BackColor = Color.MidnightBlue;
            pictureBox_araba7.BackColor = Color.MidnightBlue;
        }

        private void pictureBox_araba3_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox_araba3.BackColor = Color.Gray;

            pictureBox_araba1.BackColor = Color.MidnightBlue;
            pictureBox_araba2.BackColor = Color.MidnightBlue;           
            pictureBox_araba4.BackColor = Color.MidnightBlue;
            pictureBox_araba5.BackColor = Color.MidnightBlue;
            pictureBox_araba6.BackColor = Color.MidnightBlue;
            pictureBox_araba7.BackColor = Color.MidnightBlue;
        }

        private void pictureBox_araba6_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox_araba6.BackColor = Color.Gray;

            pictureBox_araba1.BackColor = Color.MidnightBlue;
            pictureBox_araba2.BackColor = Color.MidnightBlue;
            pictureBox_araba3.BackColor = Color.MidnightBlue;
            pictureBox_araba4.BackColor = Color.MidnightBlue;
            pictureBox_araba5.BackColor = Color.MidnightBlue;          
            pictureBox_araba7.BackColor = Color.MidnightBlue;
        }

        private void pictureBox_araba5_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox_araba5.BackColor = Color.Gray;

            pictureBox_araba1.BackColor = Color.MidnightBlue;
            pictureBox_araba2.BackColor = Color.MidnightBlue;
            pictureBox_araba3.BackColor = Color.MidnightBlue;
            pictureBox_araba4.BackColor = Color.MidnightBlue;            
            pictureBox_araba6.BackColor = Color.MidnightBlue;
            pictureBox_araba7.BackColor = Color.MidnightBlue;
        }

        private void pictureBox_araba4_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox_araba4.BackColor = Color.Gray;

            pictureBox_araba1.BackColor = Color.MidnightBlue;
            pictureBox_araba2.BackColor = Color.MidnightBlue;
            pictureBox_araba3.BackColor = Color.MidnightBlue;           
            pictureBox_araba5.BackColor = Color.MidnightBlue;
            pictureBox_araba6.BackColor = Color.MidnightBlue;
            pictureBox_araba7.BackColor = Color.MidnightBlue;
        }

        private void pictureBox_araba7_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox_araba7.BackColor = Color.Gray;

            pictureBox_araba1.BackColor = Color.MidnightBlue;
            pictureBox_araba2.BackColor = Color.MidnightBlue;
            pictureBox_araba3.BackColor = Color.MidnightBlue;
            pictureBox_araba4.BackColor = Color.MidnightBlue;
            pictureBox_araba5.BackColor = Color.MidnightBlue;
            pictureBox_araba6.BackColor = Color.MidnightBlue;
            
        }

        private void ArabaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            Application.Exit();
        }
    }
}
