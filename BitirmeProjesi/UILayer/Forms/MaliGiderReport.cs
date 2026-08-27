using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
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

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);

                string selectedType = cmbExpenseTypeFilter.SelectedItem?.ToString();

                var expenses = _expenseService.GetExpensesByFilter(startDate, endDate, selectedType);

                var reportData = expenses.Select(x => new
                {
                    Tarih = x.ExpenseDate.ToString("dd.MM.yyyy"),
                    GiderDetayi = x.ExpenseType,
                    TutarYTL = x.Amount,

                    UsdKuru = x.ExchangeRateUSD,
                    EurKuru = x.ExchangeRateEUR,

                    UsdKarsiligi = x.ExchangeRateUSD > 0 ? Math.Round(x.Amount / x.ExchangeRateUSD, 2) : 0,
                    EurKarsiligi = x.ExchangeRateEUR > 0 ? Math.Round(x.Amount / x.ExchangeRateEUR, 2) : 0
                }).ToList();

                dgvExpenseReport.DataSource = reportData;

                decimal totalYTL = reportData.Sum(x => x.TutarYTL);
                decimal totalUSD = reportData.Sum(x => x.UsdKarsiligi);
                decimal totalEUR = reportData.Sum(x => x.EurKarsiligi);

                lblTotalYTL.Text = $"Toplam TL: {totalYTL:N2} ₺";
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
