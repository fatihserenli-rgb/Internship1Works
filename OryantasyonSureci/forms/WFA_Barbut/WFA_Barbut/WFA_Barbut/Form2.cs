using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_Barbut
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private int Player1Money = 500;
        private int Player2Money = 500;

        private int Player1InMoney = 0;
        private int Player2InMoney = 0;

        private bool bPlayer1Played = false;
        private bool bPlayer2Played = false;

        private int Player1DiceResult;
        private int Player2DiceResult;
        private void btnParaYatir_Click(object sender, EventArgs e)
        {
            int DesiredMoney = Convert.ToInt32(nudParaYatir.Value);
            nudParaYatir.Value = 0;
            if (DesiredMoney <= 0)
            {
                MessageBox.Show("Geçersiz Yatırım!");
                return;
            }
            Player1Money += DesiredMoney;
            lblBakiyeBir.Text = Player1Money.ToString();

            listBox1.Items.Add($"1. oyuncu Para yatırdı. Yatırılan miktar => {DesiredMoney}, Hesaptaki miktar => {Player1Money}");

        }

        private void btnParaYatir2_Click(object sender, EventArgs e)
        {
            int DesiredMoney = Convert.ToInt32(nudParaYatir2.Value);
            nudParaYatir2.Value = 0;
            if (DesiredMoney <= 0)
            {
                MessageBox.Show("Geçersiz Yatırım!");
                return;
            }



            Player2Money += DesiredMoney;
            lblBakiyeIki.Text = Player2Money.ToString();

            listBox2.Items.Add($"2. oyuncu Para yatırdı. Yatırılan miktar => {DesiredMoney}, Hesaptaki miktar => {Player2Money}");

        }

        private void btnParaCek_Click(object sender, EventArgs e)
        {
            int DesiredMoney = Convert.ToInt32(nudParaCek.Value);
            nudParaCek.Value = 0;
            if (DesiredMoney > Player1Money)
            {
                MessageBox.Show("O kadar paran yok!");
                return;
            }

            Player1Money -= DesiredMoney;
            lblBakiyeBir.Text = Player1Money.ToString();

            listBox1.Items.Add($"1. oyuncu Para çekti. Çekilen miktar => {DesiredMoney}, Hesapta kalan miktar => {Player1Money}");

        }

        private void btnParaCek2_Click(object sender, EventArgs e)
        {
            int DesiredMoney = Convert.ToInt32(nudParaCek2.Value);
            nudParaCek2.Value = 0;
            if (DesiredMoney > Player2Money)
            {
                MessageBox.Show("O kadar paran yok!");
                return;
            }
            
            Player2Money -= DesiredMoney;
            lblBakiyeIki.Text = Player2Money.ToString();

            listBox2.Items.Add($"2. oyuncu Para çekti. Çekilen miktar => {DesiredMoney}, Hesapta kalan miktar => {Player2Money}");
        }

        private void OnInMoneyChanged()
        {
            if (Player1InMoney > 0 && Player2InMoney > 0)
            {
                btnZar1.Enabled = true;
                btnZar2.Enabled = true;
            }

            lblToplamPara.Text = Convert.ToString(Player1InMoney + Player2InMoney);
        }

        private int OnDiceRolled()
        {
            btnOrtayaYatirBir.Enabled = false;
            btnOrtayaYatirIki.Enabled = false;
            Random rnd = new Random();
            int result = rnd.Next(1, 7);

            return result;
        }

        private void btnOrtayaYatirBir_Click(object sender, EventArgs e)
        {
            int DesiredMoney = Convert.ToInt32(nudYatirBir.Value);
            nudYatirBir.Value = 0;
            if (DesiredMoney <= 0 || DesiredMoney > Player1Money)
            {
                MessageBox.Show("Geçersiz Bahis!");
                return;
            }

            listBox3.Items.Add($"1. oyuncu bahis oynadı. Oynanan miktar => {DesiredMoney}");

            Player1Money -= DesiredMoney;
            lblBakiyeBir.Text = Player1Money.ToString();

            

            Player1InMoney += DesiredMoney;
            OnInMoneyChanged();

        }

        private void btnOrtayaYatirIki_Click(object sender, EventArgs e)
        {
            int DesiredMoney = Convert.ToInt32(nudYatirIki.Value);
            nudYatirIki.Value = 0;
            if (DesiredMoney <= 0 || DesiredMoney > Player2Money)
            {
                MessageBox.Show("Geçersiz Bahis!");
                return;
            }
            listBox3.Items.Add($"2. oyuncu bahis oynadı. Oynanan miktar => {DesiredMoney}");

            Player2Money -= DesiredMoney;
            lblBakiyeIki.Text = Player2Money.ToString();

            

            Player2InMoney += DesiredMoney;
            OnInMoneyChanged();
        }

        private void OnGamePlayed()
        {
            int totalMoney = Player1InMoney + Player2InMoney;
            if(Player1DiceResult > Player2DiceResult)
            {
                MessageBox.Show("Player1 kazandı!");
                listBox3.Items.Add($"1. Oyuncu Kazandı. Kazanılan toplam puan => {totalMoney}");
                Player1Money += totalMoney;
                Player1InMoney = 0;
                Player2InMoney = 0;
                lblBakiyeBir.Text = Convert.ToString(Player1Money);
                lblToplamPara.Text = "0";
                btnZar1.Enabled = false;
            } else if ( Player2DiceResult > Player1DiceResult)
            {
                MessageBox.Show("Player2 kazandı!");
                listBox3.Items.Add($"2. Oyuncu Kazandı. Kazanılan toplam puan => {totalMoney}");
                Player2Money += totalMoney;
                Player1InMoney = 0;
                Player2InMoney = 0;
                lblBakiyeIki.Text = Convert.ToString(Player2Money);
                lblToplamPara.Text = "0";
                btnZar2.Enabled = false;
            } else
            {
                MessageBox.Show("Berabere!");
                listBox3.Items.Add($"berabera sonuçlandı. ortada kalan bahis => {totalMoney}");
            }
            lblZar1.Text = "0";
            lblZar2.Text = "0";

            bPlayer1Played = false;
            bPlayer2Played = false;

            btnOrtayaYatirBir.Enabled = true;
            btnOrtayaYatirIki.Enabled = true;

        }
        private void btnZar1_Click(object sender, EventArgs e)
        {
            btnZar1.Enabled = false;
            Player1DiceResult = OnDiceRolled();
            bPlayer1Played = true;
            listBox3.Items.Add($"1. Oyuncu zar attı. Gelen zar => {Player1DiceResult}");
            lblZar1.Text = Convert.ToString(Player1DiceResult);

            if (bPlayer2Played)
            {
                OnGamePlayed();
            }
        }

        private void btnZar2_Click(object sender, EventArgs e)
        {
            btnZar2.Enabled = false;
            Player2DiceResult = OnDiceRolled();
            bPlayer2Played = true;
            listBox3.Items.Add($"2. Oyuncu zar attı. Gelen zar => {Player2DiceResult}");
            lblZar2.Text = Convert.ToString(Player2DiceResult);

            if(bPlayer1Played)
            {
                OnGamePlayed();
            }
        }

        //Barbut oyunu
        /*
            Uygulama başladığında 2 oyuncu olacak. Her oyuncunun 500 puanı olacak. Oyuncuların puanları label ile gösterilecek.
            Para çekme işlemi bakiye tıtarını geçmeyecek. Eğer fazlası çekilmeye çalışılırsa uyarı mesajı verilecek. 
            Para yatırma işlemi de en az 1 TL olacak. Oyuncuların yatırdığı para toplamı label ile gösterilecek.
            Her oyuncunun altında bulunan listbox'larda para çekme ve yatırla işlemlerinin detayı yazacak.
            Örneğin: 
            1. Oyuncu puanına 100 TL eklendi. (Oyun kazanıldığında yazacak, kazanılan miktar kadar.)
            1. Oyuncu para çekti. Öekilen para => 5 TL (Para çektiğinde yazacak.)
            1. Oyuncu para yatırdı. Yatırılan para 100 TL (Para yatırdığında yazacak.)
            

            Uygulama başladığında zar at butonları pasif olacak. Oyuncular ortaya yatır butonlarına bastıklarında 1. Oyuncunun zar at butonu aktif olacak ve 1. Oyuncu zar atacak. Daha sonra 2. Oyuncunun zar at butonu aktif olacak ve 2. Oyuncu zar atacak. Büyük zarı atan oyuncu kazanacak ve toplam para kazanan oyuncuya eklenecek.
            Zar at butonuna basıldığında 1 ile 6 arasında rastgele sayı üretilecek ve label ile gösterilecek.
            Hangi oyuncu daha büyük zar attıysa label ile gösterilecek. Eğer berabere kalırlarsa tekrar zar atacaklar. Kazanan oyuncunun bakiyesi ortaya yatırılan toplam para kadar artacak.  
        
            Sağ üstteki lisbox'ta her oyunun detayı yazacak.
            Örneğin:
            1. Oyuncu zar attı. Gelen zar => 2
            2. Oyuncu zar attı. Gelen zar => 4
            2. Oyuncu Kazandı. Kazanılan toplam puan => {puan}
            ---------------------------------------------------------
         */
    }
}
