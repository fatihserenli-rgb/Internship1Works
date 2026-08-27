using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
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
using Teknoroma.Business.Concrete;

namespace UILayer.Forms
{
    public partial class SatisVePrimRaporuForm : Form
    {
        private SaleManager _saleService = new SaleManager();
        private Repository<SaleDetail> _saleDetailRepository = new Repository<SaleDetail>();
        private Repository<User> _userRepository = new Repository<User>();

        private User _user;
        private List<Sale> _loadedSales;

        public SatisVePrimRaporuForm(User user)
        {
            InitializeComponent();
            _user = user;
        }

        private void SatisVePrimRaporuForm_Load(object sender, EventArgs e)
        {
            LoadUsersToComboBox();

            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEndDate.Value = DateTime.Now;

            btnGenerateReport.PerformClick();
        }

        private void LoadUsersToComboBox()
        {
            // Kullanıcı kendi satışlarını görecekse
            if (_user.Role.RoleName == "Mobil Satış" || _user.Role.RoleName == "Kasa Satış")
            {
                List<User> list = new List<User> { _user };
                cmbUserFilter.DataSource = list;
                cmbUserFilter.DisplayMember = "FirstName";
                cmbUserFilter.ValueMember = "Id";
                return;
            }

            // Yöneticiyse herkesi görebilir
            var users = _userRepository.GetAll(filter: x => x.IsActive).ToList();
            users.Insert(0, new User { Id = 0, FirstName = "Tümü", LastName = "" });

            cmbUserFilter.DataSource = users;
            cmbUserFilter.DisplayMember = "FirstName";
            cmbUserFilter.ValueMember = "Id";
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);
                int selectedUserId = Convert.ToInt32(cmbUserFilter.SelectedValue);

                // İlgili tarihteki satışları çek
                _loadedSales = _saleService.GetCompletedSalesForReport(startDate, endDate);

                // ComboBox'ta belirli bir personel seçildiyse (Tümü değilse) listeyi o personele göre filtrele
                if (selectedUserId != 0)
                {
                    _loadedSales = _loadedSales.Where(x => x.UserId == selectedUserId).ToList();
                }

                // --- 1. ÜST TABLO: ÖZET VE KOTA BİLGİSİ ---
                var summaryData = _loadedSales.GroupBy(s => s.UserId).Select(group =>
                {
                    decimal totalSalesAmount = group.Sum(sale => GetSaleTotalAmount(sale.Id));
                    bool isQuotaMet = totalSalesAmount >= 10000;
                    decimal premium = isQuotaMet ? (totalSalesAmount * 0.10m) : 0m;
                    var user = _userRepository.Get(x => x.Id == group.Key);

                    return new
                    {
                        PersonelId = group.Key,
                        PersonelAdi = user != null ? $"{user.FirstName} {user.LastName}" : "Bilinmeyen",
                        ToplamCiro = totalSalesAmount,
                        KotaDurumu = isQuotaMet ? "Kotayı Aştı! (Başarılı)" : "Kotaya Ulaşamadı",
                        HakEdilenPrim = premium
                    };
                }).ToList();

                dgvPremiumSummary.DataSource = summaryData;

                decimal branchTotalCiro = summaryData.Sum(x => x.ToplamCiro);
                decimal branchTotalPremium = summaryData.Sum(x => x.HakEdilenPrim);

                lblTotalBranchSales.Text = $"Şube Toplam Ciro: {branchTotalCiro:N2} ₺";
                lblTotalPremiumPaid.Text = $"Dağıtılacak Toplam Prim: {branchTotalPremium:N2} ₺";

                // --- 2. ALT TABLO: SATIŞ DETAYLARI (YENİ EKLENEN KISIM) ---
                // Yukarıda _loadedSales zaten filtrelendiği için, direkt alt tabloya aktarabiliriz
                var detailedSalesData = _loadedSales.Select(s =>
                {
                    var u = _userRepository.Get(x => x.Id == s.UserId);
                    return new
                    {
                        SatisNo = s.Id,
                        Personel = u != null ? $"{u.FirstName} {u.LastName}" : "Bilinmeyen", // Tümü seçildiğinde kimin satışı olduğunu anlamak için eklendi
                        Kasa = s.RegisterNumber,
                        Tarih = s.SaleDate.ToString("dd.MM.yyyy HH:mm"),
                        FaturaTutari = GetSaleTotalAmount(s.Id)
                    };
                }).ToList();

                dgvPersonnelSales.DataSource = detailedSalesData;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor oluşturulurken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal GetSaleTotalAmount(int saleId)
        {
            var details = _saleDetailRepository.GetAll(x => x.SaleId == saleId);
            return details.Sum(x => x.Quantity * x.UnitPrice);
        }
    }
}
