using DataAccessLayer.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TcmbKurUygulamasi;
using Teknoroma.Business.Concrete;

namespace UILayer.Forms
{
    public partial class YeniGiderForm : Form
    {
        public YeniGiderForm()
        {
            InitializeComponent();
        }

        private ExpenseManager _expenseService = new ExpenseManager();
        private async void YeniGiderForm_Load(object sender, EventArgs e)
        {
            if (cmbExpenseType.Items.Count > 0)
            {
                cmbExpenseType.SelectedIndex = 0;
            }

            var service = new TcmbKurService();
            var (usd, eur) = await service.GetUsdAndEurRatesAsync();

            numUsdRate.Value = usd.ForexBuying;
            numEurRate.Value = eur.ForexBuying;
        }
        
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbExpenseType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cmbExpenseType.Text))
            {
                MessageBox.Show("Lütfen bir gider türü seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numAmount.Value <= 0)
            {
                MessageBox.Show("Gider tutarı 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string finalExpenseType = cmbExpenseType.Text;

                Expense newExpense = new Expense
                {
                    ExpenseType = finalExpenseType,
                    Amount = numAmount.Value,
                    ExpenseDate = dtpExpenseDate.Value,
                    ExchangeRateUSD = numUsdRate.Value,
                    ExchangeRateEUR = numEurRate.Value
                };

                _expenseService.AddExpense(newExpense);

                MessageBox.Show("Gider başarıyla muhasebe kayıtlarına işlendi!", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                numAmount.Value = 0;
                dtpExpenseDate.Value = DateTime.Now;

            }
            catch (Exception ex)
            {
                string errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show(errorMessage, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
