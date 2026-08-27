using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_AtYarisi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int Speed_H1;
        private int Speed_H2;
        private int Speed_H3;

        private int Winner;

        private void Form1_Load(object sender, EventArgs e)
        {
            int FirstSpeed = lblFinish.Left / 80;
            int SecondSpeed = lblFinish.Left / 85;
            int ThirdSpeed = lblFinish.Left / 90;
            Random rnd = new Random();
            switch(rnd.Next(1,4))
            {
                case 1:
                    Speed_H1 = FirstSpeed;
                    Winner = 1;
                    this.BackColor = Color.Red;
                    switch(rnd.Next(1,3))
                    {
                        case 1:
                            Speed_H2 = SecondSpeed;
                            Speed_H3 = ThirdSpeed;
                            break;
                        case 2:
                            Speed_H3 = SecondSpeed;
                            Speed_H2 = ThirdSpeed;
                            break;
                    }
                    break;
                case 2:
                    Speed_H2 = FirstSpeed;
                    Winner = 2;
                    this.BackColor = Color.Blue;
                    switch (rnd.Next(1, 3))
                    {
                        case 1:
                            Speed_H1 = SecondSpeed;
                            Speed_H3 = ThirdSpeed;
                            break;
                        case 2:
                            Speed_H3 = SecondSpeed;
                            Speed_H1 = ThirdSpeed;
                            break;
                    }
                    break;
                case 3:
                    Speed_H3 = FirstSpeed;
                    Winner = 3;
                    this.BackColor = Color.Green;
                    switch (rnd.Next(1, 3))
                    {
                        case 1:
                            Speed_H1 = SecondSpeed;
                            Speed_H2 = ThirdSpeed;
                            break;
                        case 2:
                            Speed_H2 = SecondSpeed;
                            Speed_H1 = ThirdSpeed;
                            break;
                    }
                    break;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pbAt1.Left += Speed_H1;
            pbAt2.Left += Speed_H2;
            pbAt3.Left += Speed_H3;
            
            if (pbAt1.Right >= lblFinish.Left)
            {
                //pbAt1.Left = lblFinish.Left;
                OnEnd();
            }
            if (pbAt2.Right >= lblFinish.Left)
            {
                //pbAt2.Left = lblFinish.Left;
                OnEnd();
            }
            if (pbAt3.Right >= lblFinish.Left)
            {
                //pbAt3.Left = lblFinish.Left;
                OnEnd();
            }
        }


        private void OnEnd()
        {
            timer1.Stop();
            MessageBox.Show($"{Winner} numaralı at kazandı.");
            DialogResult dialogResult = MessageBox.Show("tekrar oynamak istiyor musunuz ?", "", MessageBoxButtons.YesNo);
            switch (dialogResult)
            {
                case DialogResult.Yes:
                    Application.Restart();
                    break;
                case DialogResult.No:
                    Application.Exit();
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (numericUpDown1.Value > 0)
            {
                btnBaslat.Enabled = true;
            }
            else
            {
                if (numericUpDown2.Value <= 0 && numericUpDown3.Value <= 0) btnBaslat.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (numericUpDown2.Value > 0)
            {
                btnBaslat.Enabled = true;
            }
            else
            {
                if (numericUpDown1.Value <= 0 && numericUpDown3.Value <= 0) btnBaslat.Enabled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (numericUpDown3.Value > 0)
            {
                btnBaslat.Enabled = true;
            }
            else
            {
                if (numericUpDown1.Value <= 0 && numericUpDown2.Value <= 0) btnBaslat.Enabled = false;
            }
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;//
            timer1.Start();
        }



        /*
            Atlar finish çizgisine doğru hareket edecekler. Ancak hangi atın ilk önce finish çizgisine geleceğini bilemeyeceğiz.
            Yarış başlat butonuna basılmadan başlamayacak. Yarış başladıktan sonra atlar finish çizgisine doğru hareket edecekler. Ancak yatır butonlarından birine tıklanmadan başlatma butonu aktif olmayacak. Yatır butonlarından birine tıklanmasıyla birlikte başlat butonu aktif olacak ve yarış başlatılabilecek..
                            
            Yarış başladıktan sonra atlar finish çizgisine doğru hareket edecekler. Ancak hangi atın ilk önce finish çizgisine geleceğini bilemeyeceğiz. Atlar finish çizgisine ulaştığında yarış duracak ve kazanan atın numarası ekrana yazdırılacak. Kazanan atın numarası ekrana yazdırıldıktan sonra kullanıcıya tekrar oynamak isteyip istemediği sorulacak. Eğer kullanıcı tekrar oynamak isterse yarış yeniden başlatılacak, istemezse uygulama kapanacak.
            
            Yarış başlayınca sağ altta bulunan spiker label'a hangi atın önde olduğunu yazdırılacak. Örneğin 1. at önde ise "1. At önde" yazacak, 2. at önde ise "2. At önde" yazacak, 3. at önde ise "3. At önde" yazacak.
         */
    }
}
