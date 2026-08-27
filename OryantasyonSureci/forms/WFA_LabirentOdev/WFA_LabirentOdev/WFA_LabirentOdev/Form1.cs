using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_LabirentOdev
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Walls.Add(lbl1);
            Walls.Add(label1); Walls.Add(label2);
            Walls.Add(label3); Walls.Add(label4);
            Walls.Add(label5); Walls.Add(label6);
            Walls.Add(label7);
            Walls.Add(label9); Walls.Add(label10);
            Walls.Add(label11); Walls.Add(label12);

            Buttons.Add(btn1); Buttons.Add(btn2);
            Buttons.Add(btn3); Buttons.Add(btn4);
            Buttons.Add(btn5); Buttons.Add(btn6);
            Buttons.Add(btn7); Buttons.Add(btn8);
            Buttons.Add(btn9);
        }
        private List<System.Windows.Forms.Label> Walls = new List<System.Windows.Forms.Label>(12);
        private List<System.Windows.Forms.Button> Buttons = new List<System.Windows.Forms.Button>(9);
        private int TotalPoint;
        private void OnPlayerDied()
        {
            EEndCause endcause = EEndCause.PlayerDied;
            OnGameEnd(endcause);
        }

        private enum EEndCause
        {
            PlayerDied,
            PlayerWon,
            MAX
        }
        private void OnGameEnd(EEndCause EndCause)
        {
            switch (EndCause)
            {
                case EEndCause.PlayerDied:
                    MessageBox.Show($"Kaybettiniz! Toplam puanınız: {TotalPoint}");
                    break;
                case EEndCause.PlayerWon:
                    MessageBox.Show($"Kazandınız! Toplam puanınız: {TotalPoint}");
                    break;
            }
           Application.Exit();
        }

        private void OnGameStart()
        {
            foreach (var item in Walls)
            {
                item.Visible = true;
            }
            foreach (var item in Buttons)
            {
                item.Visible = true;
            }
            lblNick.Text = txtNick.Text;
            lblNick.Visible = true;
            label8.Visible = true;
            label17.Visible = true;
            lblSonuc.Visible = true;
            btnToplam.Visible = true;
        }

        private void OnPlayerGetPoint(Button button,int point)
        {
            TotalPoint += point;
            button.Visible = false;
            lblSonuc.Text = Convert.ToString(TotalPoint);
        }

        private void label1_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void lbl1_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label4_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label3_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label2_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label5_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label6_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label7_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label9_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label10_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label11_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void label12_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerDied();
        }

        private void btn1_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn1, 2);
        }

        private void btn2_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn2, 2);
        }

        private void btn3_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn3, 2);
        }

        private void btn4_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn4, 2);
        }

        private void btn5_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn5, 2);
        }

        private void btn6_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn6, 2);
        }

        private void btn7_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn7, 2);
        }

        private void btn8_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn8, 2);
        }

        private void btn9_MouseEnter(object sender, EventArgs e)
        {
            OnPlayerGetPoint(btn9, 10);
        }

        private void label8_MouseEnter(object sender, EventArgs e) //Finish label
        {
            EEndCause endcause = EEndCause.PlayerWon;
            OnGameEnd(endcause);
        }

        private void OnTextChanged()
        {
            if (textBox1.Text != "" && textBox2.Text != "" && txtNick.Text != "")
            {
                btnBasla.Enabled = true;
            }
            else
            {
                btnBasla.Enabled = false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            OnTextChanged();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            OnTextChanged();
        }

        private void txtNick_TextChanged(object sender, EventArgs e)
        {
            OnTextChanged();
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            OnGameStart();
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            txtNick.Enabled = false;
            btnBasla.Enabled = false;
        }


        /*
         
        --Uygulama başlatıldığında ekranda sadece 'Oyuncu Bilgileri' formu gözüksün ve altındaki 'Bilgileri doldurun' butonu görünsün. 
        --Kullanıcı bilgileri dordurduğunda buton yeşile dönsün ve üzerinde 'Başlat' yazısı yazsın.
        --Labirentin sağ altında label içerisinde kullanıcının girmiş olduğu NickName yer alacak. Bu işlem yapılmadan labirent gösterilmeyecek. 
        --İşlem onaylandıktan (Başlat butonuna tıklandıktan) sonra labirent görünür olacak.

        --Uygulama başlatıldığında kırmızı alanlara mouse ile dokunulursa "Kaybettiniz! Toplam puanınız: PUAN", Finish butonuna dokunulursa "Kazandınız! Toplam puanınız: PUAN" mesajını mesaj kutusunda gösterin.
        --Labirent içerisinde bulunan butonlardan herhangi birinin üzerine mouse ile gelindiğinde üzerine gelinen buton kaybolsun (gizlensin)
        --Sarı renkte olan butonların her biri 2 puan değerinde gri renkte olan buton 10 puan değerinde olacak.
        --Her butonun üzerine geldiğinde o butona ait puan sağ tarafta bulunan "Toplam Puan" isimli label de yazdırılacak.
        --Kullanıcı Finish kutusuna veya kırmızı duvarlara mouse ile geldiğinde bütün butonlar gizlenecek.
        

         */
    }
}
