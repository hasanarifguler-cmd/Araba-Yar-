using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Araba_Yarışı
{
    public partial class GirisForm : Form
    {
        Image secilenAraba;
        public GirisForm()
        {
            InitializeComponent();
        }
        public GirisForm(Image  SecilenAraba)
        {
            InitializeComponent();
            this.secilenAraba = SecilenAraba;
            
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (secilenAraba != null)
            {
                Form1 form1 = new Form1(secilenAraba);
                form1.Show();
            }
            else
            {
                Form1 form1 = new Form1();
                form1.Show();
            }
           
            
        }

        private void GirisForm_Load(object sender, EventArgs e)
        {
           
        }

        private void btn_AracGozAt_Click(object sender, EventArgs e)
        {
            this.Hide();

            ArabaForm arabaForm = new ArabaForm();
            arabaForm.Show();
        }

        private void btn_Bilgi_Click(object sender, EventArgs e)
        {
            MessageBox.Show(" Bu oyun Windows Forms uygulaması ile yapılmıştır. \n \n"
                +"Yıldızlar : Oyun süresince topladığınız her yıldız sayılır ve oyun sonunda ulaşmış olduğunuz skorun üzerine eklenir."
                + "\n \n Hareket: Hareket yön tuşları ile yapılır ; Sola Yönelme : <  ,  Sağa Yönelme : >"
                , "Bilgilendirme"
                ,MessageBoxButtons.OK
                ,MessageBoxIcon.Information);
        }

        private void GirisForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
