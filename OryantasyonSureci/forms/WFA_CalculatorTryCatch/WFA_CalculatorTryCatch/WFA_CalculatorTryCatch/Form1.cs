using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_CalculatorTryCatch
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void btnTopla_Click(object sender, EventArgs e)
        {
            lblHata.Visible = false;
            String txt1 = txtSayi1.Text, txt2 = txtSayi2.Text;
            try
            {
                Double num1 = Convert.ToDouble(txt1);
                Double num2 = Convert.ToDouble(txt2);
                Double result = num1 + num2;
                listBox1.Items.Add($"Toplama islemi: {num1} + {num2} = {result}");
                lblSonuc.Text = Convert.ToString(result);
            } catch
            {
                lblHata.Visible = true;
                listBox2.Items.Add($"Islem: {txt1} + {txt2}. Hata sebebi: sayi olmamasi");
            }
        }

        private void btnCikar_Click(object sender, EventArgs e)
        {
            lblHata.Visible = false;
            String txt1 = txtSayi1.Text, txt2 = txtSayi2.Text;
            try
            {
                Double num1 = Convert.ToDouble(txt1);
                Double num2 = Convert.ToDouble(txt2);
                Double result = num1 - num2;
                listBox1.Items.Add($"Cikarma islemi: {num1} - {num2} = {result}");
                lblSonuc.Text = Convert.ToString(result);
            }
            catch
            {
                lblHata.Visible = true;
                listBox2.Items.Add($"Islem: {txt1} - {txt2}. Hata sebebi: sayi olmamasi");
            }
        }

        private void btnCarp_Click(object sender, EventArgs e)
        {
            lblHata.Visible = false;
            String txt1 = txtSayi1.Text, txt2 = txtSayi2.Text;
            try
            {
                Double num1 = Convert.ToDouble(txt1);
                Double num2 = Convert.ToDouble(txt2);
                Double result = num1 * num2;
                listBox1.Items.Add($"Toplama islemi: {num1} * {num2} = {result}");
                lblSonuc.Text = Convert.ToString(result);
            }
            catch
            {
                lblHata.Visible = true;
                listBox2.Items.Add($"Islem: {txt1} * {txt2}. Hata sebebi: sayi olmamasi");
            }
        }

        private void btnBol_Click(object sender, EventArgs e)
        {
            lblHata.Visible = false;
            String txt1 = txtSayi1.Text, txt2 = txtSayi2.Text;
            try
            {
                Double num1 = Convert.ToDouble(txt1);
                Double num2 = Convert.ToDouble(txt2);

                    if(num2 == 0) { throw new DivideByZeroException(); }
                    Double result = num1 / num2;
                    listBox1.Items.Add($"Bolme islemi: {num1} / {num2} = {result}");
                    lblSonuc.Text = Convert.ToString(result);

            }
            catch (Exception ex)
            {
                lblHata.Visible = true;
                listBox2.Items.Add($"Islem: {txt1} / {txt2}. Hata sebebi: sayi olmamasi");
            }
        }


        /*
-- Kullanıcı sayı 1 ve sayı 2 kutucukların sayılar girsin.
-- Daha sonra aşağısında bulunan '+, - , /, *' butonlarından bir tanesine bastığında gerekli matematiksel işlem yapılsın.
-- İşlem sonucu lblSonuc adlı label'a yazdırılsın.
-- Ayrıca yapılan her işlem listbox1 içerisinde yazdırılsın. Örneğin: 'Toplama İşlemi: sayi1 + sayi2 = toplam sonucu' veya 'Çarpma İşlemi: sayi1 * sayi2 = Çarpım Sonucu' şeklinde olacak.
--Eğer işlem sırasında bir hata alınırsa lblHata etiketine yazdırılacak. Hata yoksa lblHata etiketi görünmeyecek. Ayrıca listbox2 içerisine hata alınan değer ve Hata türü yazdırılacak.
listbox2 formatı => 'Sayi1: Sayi & Sayi2: Sayi => Hata türü' şeklinde olacak.

*/

    }
}
        
    
