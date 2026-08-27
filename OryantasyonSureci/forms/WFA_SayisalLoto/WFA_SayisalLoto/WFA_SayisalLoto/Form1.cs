using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WFA_SayisalLoto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int[] Loto;
        private int[] Kuponlar;
        private HashSet<int>[] KuponDegerleri;
        private void Form1_Load(object sender, System.EventArgs e)
        {
            Loto = new int[50];
            Kuponlar = new int[50];
            KuponDegerleri = new HashSet<int>[8];
            for (int i = 0; i < 8; ++i) KuponDegerleri[i] = new HashSet<int>();

            for(int i = 1; i <= 50; ++i)
            {
                Loto[i-1] = i;
                Kuponlar[i-1] = i;
            }

            listBox1.SelectionMode = SelectionMode.MultiSimple;
            listBox2.SelectionMode = SelectionMode.MultiSimple;
            listBox3.SelectionMode = SelectionMode.MultiSimple;
            listBox4.SelectionMode = SelectionMode.MultiSimple;
            listBox5.SelectionMode = SelectionMode.MultiSimple;
            listBox6.SelectionMode = SelectionMode.MultiSimple;
            listBox7.SelectionMode = SelectionMode.MultiSimple;
            listBox8.SelectionMode = SelectionMode.MultiSimple;
        }

        private void RandomizeLoto()
        {
            Random rnd = new Random();
            for(int i = 0; i < 50; ++i)
            {
                int RandomIndex = rnd.Next(1,50);
                int temp = Loto[i];
                Loto[i] = Loto[RandomIndex];
                Loto[RandomIndex] = temp;
            }
        }

        private void RandomizeKupon()
        {
            Random rnd = new Random();

            for (int i = 0; i < 50; ++i)
            {
                int RandomIndex = rnd.Next(1, 50);
                int temp = Kuponlar[RandomIndex];
                Kuponlar[RandomIndex] = Kuponlar[i];
                Kuponlar[i] = temp;
            }
        }

        private void FillListBoxes()
        {
            Random rnd = new Random();
            HashSet<int> currentSet = KuponDegerleri[0];
            for (int i = 0; i < 8; ++i)
            {
                RandomizeKupon();
                int StartIndex = rnd.Next(0, 44);
                switch (i) { 
                    case 0: currentSet = KuponDegerleri[0]; break;
                    case 1: currentSet = KuponDegerleri[1]; break;
                    case 2: currentSet = KuponDegerleri[2]; break;
                    case 3: currentSet = KuponDegerleri[3]; break;
                    case 4: currentSet = KuponDegerleri[4]; break;
                    case 5: currentSet = KuponDegerleri[5]; break;
                    case 6: currentSet = KuponDegerleri[6]; break;
                    case 7: currentSet = KuponDegerleri[7]; break;
                }
                currentSet.Clear();
                for(int j = StartIndex; j < StartIndex + 6; ++j)
                {
                    currentSet.Add(Kuponlar[j]);
                }
            }
            ListBox currentBox = listBox1;
            for(int i = 0; i < 8; ++i)
            {
                switch (i)
                {
                    case 0: currentBox = listBox1; break;
                    case 1: currentBox = listBox2; break;
                    case 2: currentBox = listBox3; break;
                    case 3: currentBox = listBox4; break;
                    case 4: currentBox = listBox5; break;
                    case 5: currentBox = listBox6; break;
                    case 6: currentBox = listBox7; break;
                    case 7: currentBox = listBox8; break;
                }
                currentBox.Items.Clear();
                currentSet = KuponDegerleri[i];
                foreach(var item in currentSet)
                {
                    currentBox.Items.Add(item);
                }
            }
        }

        private void FillLoto()
        {
            RandomizeLoto();
            Random rnd = new Random();
            int StartIndex = rnd.Next(0, 44);
            for (int i = 0; i < 6; ++i)
            {
                Label currentLabel = lblBirinciSayi;
                switch(i)
                {
                    case 0: currentLabel = lblBirinciSayi; break;
                    case 1: currentLabel = lblIkinciSayi; break;
                    case 2: currentLabel = lblUcuncuSayi; break;
                    case 3: currentLabel = lblDorduncuSayi; break;
                    case 4: currentLabel = lblBesinciSayi; break;
                    case 5: currentLabel = lblAltinciSayi; break;
                }
                currentLabel.Text = Convert.ToString(Loto[StartIndex + i]);
            }
            List<int> kazananlar = new List<int>();
            for (int i = 0; i < 8; ++i)
            {
                ListBox currentBox = listBox1;
                Label currentLabel = lblTutanBir;
                switch (i)
                {
                    case 0: currentBox = listBox1; currentLabel = lblTutanBir; break;
                    case 1: currentBox = listBox2; currentLabel = lblTutanIki; break;
                    case 2: currentBox = listBox3; currentLabel = lblTutanUc; break;
                    case 3: currentBox = listBox4; currentLabel = lblTutanDort; break;
                    case 4: currentBox = listBox5; currentLabel = lblTutanBes; break;
                    case 5: currentBox = listBox6; currentLabel = lblTutanAlti; break;
                    case 6: currentBox = listBox7; currentLabel = lblTutanYedi; break;
                    case 7: currentBox = listBox8; currentLabel = lblTutanSekiz; break;
                }
                
                int count = 0;
                for(int j = 0; j < 6; ++j)
                {
                    if (KuponDegerleri[i].Contains(Loto[StartIndex + j]))
                    {
                        ++count;
                        currentBox.SelectedItem = Loto[StartIndex + j];
                    }
                    
                }/**/
                currentLabel.Text = "Tutan adet: " + Convert.ToString(count);
                if(count >= 4)
                {
                    kazananlar.Add(i);
                }
            }
            foreach(var item in kazananlar)
            {
                MessageBox.Show($"{item + 1} numaralı kupon para kazandı!");
            }
        }/**/

        private void btnRastgele_Click(object sender, EventArgs e)
        {
            FillListBoxes();
            btnCek.Enabled = true;
        }

        private void btnCek_Click(object sender, EventArgs e)
        {
            listBox1.SelectedItems.Clear();
            listBox2.SelectedItems.Clear();
            listBox3.SelectedItems.Clear();
            listBox4.SelectedItems.Clear();
            listBox5.SelectedItems.Clear();
            listBox6.SelectedItems.Clear();
            listBox7.SelectedItems.Clear();
            listBox8.SelectedItems.Clear();
            FillLoto();
            lblTutanBir.Visible = true;
            lblTutanIki.Visible = true;
            lblTutanAlti.Visible = true;
            lblTutanBes.Visible = true;
            lblTutanDort.Visible = true;
            lblTutanSekiz.Visible = true;
            lblTutanUc.Visible = true;
            lblTutanYedi.Visible = true;
            //btnCek.Enabled = false;
        }

        /*
            Rastgele butonuna basıldığında alttaki listbox'lara 1 - 50 arasında rastgele 6 sayı gelecek. Her listbox'taki sayılar birbirinden farklı olacak. 

            Daha sonra çek butonuna basıldığında en üstteki label'lara 1 - 50 arasında rastgele 6 sayı gelecek. Her label'daki sayılar birbirinden farklı olacak.
            
            Çek butonuna basılıp sayılar gelince kontrol işlemi başlayacak ve listbox'lardaki sayılar ile label'lardaki sayılar karşılaştırılacak. Her listbox'ta kaç adet tuttuğu label'lara yazılacak. Tutan sayıalr seçili olarak gösterilecek. 6 tutturan olursa mesaj kutusu ile bilgilendirme yapılacak.
        */
    }
}
