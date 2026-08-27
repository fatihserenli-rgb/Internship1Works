using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_TahminEt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int SecretNum;
        private int maxNum = 10;
        private int minNum = 1;
        private int level = 1;
        private int MaxGuesses = 5;
        private int UsedGuesses = 0;
        private bool ShouldStartNewLevel = false;
        private void OnLevelStart()
        {
            Random rnd = new Random();
            SecretNum = rnd.Next(minNum,maxNum);

            UsedGuesses = 0;

            lblTutulan.Visible = false;
            lblTutulan.Text = "Tutulan sayı: " + Convert.ToString(SecretNum);
            lblSonuc.Text = $"{level}. seviyedesiniz. {minNum} ile {maxNum} arasında bir sayı giriniz.";

            lblLevel.Text = Convert.ToString(level);
            lblHak.Text = Convert.ToString(MaxGuesses);

            txtTahmin.Text = "";
        }

        private void OnPlayerLose()
        {
            lblSonuc.Text = $"Yanlış tahmin başka hakkınız kalmadı. Tutulan sayı {SecretNum} idi.";
            btnTahmin.Enabled = false;
        }

        private void btnTahmin_Click(object sender, EventArgs e)
        {
            if (ShouldStartNewLevel) return;
            try
            {
                int guess = Convert.ToInt32(txtTahmin.Text);
                
                if (guess == SecretNum) {
                    lblSonuc.Text = $"Doğru tahmin. Tutulan Sayı => {SecretNum} / Yapılan Tahmin => {guess}";

                    listBox1.Items.Add($"Tahmin Edilen => {guess} / Tutulan->{SecretNum} / Seviye => {level}");
                    ++level;
                    maxNum += 10;
                    UsedGuesses = 0;
                    ShouldStartNewLevel = true;
                } else {
                    listBox1.Items.Add($"Tahmin Edilen => {guess} / Seviye => {level}");
                    UsedGuesses++;
                    lblHak.Text = Convert.ToString(MaxGuesses - UsedGuesses);
                    if (UsedGuesses == 5) {
                        OnPlayerLose();
                        return;
                    }
                    if(SecretNum > guess)
                    {
                        lblSonuc.Text = $"Yanlış tahmin. Daha büyük bir sayı girin.";
                    } else
                    {
                        lblSonuc.Text = $"Yanlış tahmin. Daha küçük bir sayı girin.";
                    }
                }
            }
            catch {
                MessageBox.Show("lütfen sayı girin.");
            }
        }

        private void txtTahmin_Click(object sender, EventArgs e)
        {
            if (ShouldStartNewLevel) {
                ShouldStartNewLevel = false;
                OnLevelStart();
            }
        }

        private void txtTahmin_MouseEnter(object sender, EventArgs e)
        {
            if (!ShouldStartNewLevel) {
                toolTip1.SetToolTip(txtTahmin, $"{level}. seviyedesiniz. {minNum} ile {maxNum} arasında bir sayı giriniz.");
            } else
            {
                toolTip1.SetToolTip(txtTahmin, $"{level}. seviyeyi tamamladınız. sonraki seviyeye geçmek için buraya tıklayın.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            OnLevelStart();
        }

        /*
            Uygulama 1. seviyede başlayacak. Her doğru tahminde seviye 1 artacak.
            1. Seviye de 1 - 10 arasında sayı tutulacak. 2. seviyede 1 - 20 şeklinde her seviyede 10 ve katları olarak sayı tutma aralığı artacak.
            Her seviye için 5 tahmin hakkı bulunacak. Kullanıcı "Tahmin Et" bölümünde tutulan sayısı tahmin etmeye çalışacak. Tahmin Et butonuna bastığın da tutulan sayıdan yukarıda ise "Lütfen daha küçük bir sayı giriniz.", aşağıda ise "Lütfen daha büyük bir sayı giriniz." yazacak. 
            Her yanlış tahminde "Tahmin Hakkı" 1 azalacak.
            Eğer 5 tahmin de sayı bilinemezse "Başka tahmin hakkınız kalmal!!" yazacak ve tahmin etme butonu pasif hale getirilecek.
            Eğer sayı doğru bilinirsa Seviye 1 artacak. Tahmin haklarıda tekrar 5'e yükseltilecek. Yani resetlenecek. 

            Tahmin etme kutusuna mouse ile gelindiğinde bilgilendirme yerinde aşağıdaki gibi yazı yazsın.
            {seviye}. seviyedesiniz 1 ile {seviye}*10 arasında bir sayı giriniz. (Mesela 2. seviye ise => 1 ile 20 yazacak.)

            Her yapılan tahminde sağdaki listbox'a yazılacak. Örneğin:
            Tahmin Edilen => {sayı} - Seviye => {seviye} 

            Eğer doğru tahmin yapılırsa aşağıdaki gibi yazsın.
            Tahmin Edilen => {sayı} - Tutulan => {sayı} - Seviye => {seviye}
        */


    }
}
