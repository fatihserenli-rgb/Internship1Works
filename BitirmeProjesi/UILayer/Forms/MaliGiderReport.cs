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
using Teknoroma.DataAccess;

namespace UILayer.Forms
{
    public partial class MaliGiderReport : Form
    {
        public MaliGiderReport()
        {
            InitializeComponent();
        }

        private ExpenseManager _expenseService = new ExpenseManager();
        private void MaliGiderReport_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEndDate.Value = DateTime.Now;

            if (cmbExpenseTypeFilter.Items.Count > 0)
            {
                cmbExpenseTypeFilter.SelectedIndex = 0;
            }

            btnGenerateReport.PerformClick();
        }

        private async void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);

                string selectedType = cmbExpenseTypeFilter.SelectedItem?.ToString();

                var expenses = _expenseService.GetExpensesByFilter(startDate, endDate, selectedType);

                var service = new TcmbKurService();
                var (usd, eur) = await service.GetUsdAndEurRatesAsync();

                var reportData = expenses.Select(x => new
                {
                    Tarih = x.ExpenseDate.ToString("dd.MM.yyyy"),
                    GiderDetayi = x.ExpenseType,
                    TutarTL = x.Amount,

                    UsdKuru = usd.ForexBuying,
                    EurKuru = eur.ForexBuying,

                    UsdKarsiligi = usd.ForexBuying > 0 ? Math.Round(x.Amount / usd.ForexBuying, 2) : 0,
                    EurKarsiligi = eur.ForexBuying > 0 ? Math.Round(x.Amount / eur.ForexBuying, 2) : 0
                }).ToList();

                dgvExpenseReport.DataSource = reportData;

                decimal totalTL = reportData.Sum(x => x.TutarTL);
                decimal totalUSD = reportData.Sum(x => usd.ForexBuying);
                decimal totalEUR = reportData.Sum(x => eur.ForexBuying);

                lblTotalYTL.Text = $"Toplam TL: {totalTL:N2} ₺";
                lblTotalUSD.Text = $"Toplam USD: {totalUSD:N2} $";
                lblTotalEUR.Text = $"Toplam EUR: {totalEUR:N2} €";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor oluşturulurken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
