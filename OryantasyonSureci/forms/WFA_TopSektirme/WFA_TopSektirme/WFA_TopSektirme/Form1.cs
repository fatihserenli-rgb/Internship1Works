using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_TopSektirme
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitTimer();
        }
        private int Speed_X = 0;
        private int Speed_Y = 0;
        private int windowsize_x = 1280;
        private int windowsize_y = 720;
        bool exitRequest = false;

        private System.Windows.Forms.Timer gameTimer;
        public void InitTimer()
        {
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameTimer_Tick;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            pictureBox1.Left += Speed_X;
            pictureBox1.Top += Speed_Y;

            if (pictureBox1.Left >= windowsize_x) { pictureBox1.Left = windowsize_x; Speed_X = -Speed_X; }
            if (pictureBox1.Left <= 0) { pictureBox1.Left = 0; Speed_X = -Speed_X; }

            if (pictureBox1.Top >= windowsize_y) { pictureBox1.Top = windowsize_y; Speed_Y = -Speed_Y; }
            if (pictureBox1.Top <= 50) { pictureBox1.Top = 50; Speed_Y = -Speed_Y; }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Application.Exit();
            else if (e.KeyCode == Keys.S) { Speed_X = 0; Speed_Y = 0; gameTimer.Stop(); }
            else if (e.KeyCode == Keys.D) { Speed_X = 25; gameTimer.Start(); }
            else if (e.KeyCode == Keys.T) { Speed_Y = -25; gameTimer.Start(); }
            //
            else if(e.KeyCode == Keys.Right) { Speed_X = 0; pictureBox1.Left += 25; if (pictureBox1.Left >= 1280) pictureBox1.Left = 1280; }
            else if (e.KeyCode == Keys.Left) { Speed_X = 0; pictureBox1.Left -= 25; if (pictureBox1.Left <= 0) pictureBox1.Left = 0; }
            else if (e.KeyCode == Keys.Up) { Speed_Y = 0; pictureBox1.Top -= 25; if (pictureBox1.Top <= 50) pictureBox1.Top = 50; }
            else if (e.KeyCode == Keys.Down) { Speed_Y = 0; pictureBox1.Top += 25; if (pictureBox1.Top >= 720) pictureBox1.Top = 720; }
        }

        private void Form1_Leave(object sender, EventArgs e)
        {
            MessageBox.Show("emin misin");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("emin misin", "Form Kapatma!", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                MessageBox.Show("Kapanıyor");
                Application.Exit();
            }
            else
            {
                MessageBox.Show("asdsad");
            }
        }
        /*
Klavye yön tuşları ile topu hareket ettireceksiniz.  Sağ, Sol, yukarı ve aşağı manuel olarak topu hareket ettirebilmelisiniz.

D tuşuna basınca top sağa doğru otomatik olarak hareket etmeye başlayacak.  S tuşuna basınca duracak.  T tuşuna basınca yukarı doğru otomatik olarak hareket etmeye başlayacak.  S tuşuna basınca duracak.

Otomatik hareket ederken top formun kenarına çarpınca yön değiştirecek ve diğer tarafa doğru hareket etmeye devam edecek.  Yani top formun içinde sektirilecek.         
*/
    }
}
