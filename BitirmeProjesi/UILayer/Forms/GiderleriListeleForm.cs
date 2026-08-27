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
    public partial class GiderleriListeleForm : Form
    {
        public GiderleriListeleForm()
        {
            InitializeComponent();
        }

        private ExpenseManager _expenseService = new ExpenseManager();
        private void GiderleriListeleForm_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEndDate.Value = DateTime.Now;

            if (cmbExpenseType.Items.Count > 0)
            {
                cmbExpenseType.SelectedIndex = 0;
            }

            btnListExpenses.PerformClick();
        }

        private void btnListExpenses_Click(object sender, EventArgs e)
        {
            LoadExpenses();
        }

        private async void LoadExpenses()
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);
                string selectedType = cmbExpenseType.SelectedItem?.ToString();

                var expenses = _expenseService.GetExpensesByFilter(startDate, endDate, selectedType);
                var service = new TcmbKurService();
                var (usd, eur) = await service.GetUsdAndEurRatesAsync();
                var listData = expenses.Select(x => new
                {
                    Id = x.Id,
                    Tarih = x.ExpenseDate.ToString("dd.MM.yyyy HH:mm"),
                    GiderDetayi = x.ExpenseType,
                    TutarYTL = x.Amount,
                    KurUSD = usd.ForexBuying,
                    KurEUR = eur.ForexBuying
                }).ToList();

                dgvExpenses.DataSource = listData;

                decimal totalYTL = listData.Sum(x => x.TutarYTL);
                lblTotalAmount.Text = $"Listelenen Toplam Gider: {totalYTL:N2} ₺";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giderler listelenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteExpense_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz gider kaydını tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(dgvExpenses.CurrentRow.Cells["Id"].Value);

            DialogResult dialog = MessageBox.Show("Seçili gider kaydını kalıcı olarak silmek (iptal etmek) istediğinize emin misiniz?",
                                                  "Silme Onayı",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (dialog == DialogResult.Yes)
            {
                try
                {
                    _expenseService.DeleteExpense(selectedId);

                    MessageBox.Show("Gider kaydı başarıyla silindi ve muhasebeden düşüldü.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadExpenses();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
