using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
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

namespace UILayer.Forms
{
    public partial class EnCokSatanlarRaporForm : Form
    {
        public EnCokSatanlarRaporForm()
        {
            InitializeComponent();
        }

        private ProductManager _productService = new ProductManager();
        private CategoryManager _categoryService = new CategoryManager();
        private Repository<Sale> _saleRepository = new Repository<Sale>();
        private Repository<SaleDetail> _saleDetailRepository = new Repository<SaleDetail>();

        private void EnCokSatanlarRaporForm_Load(object sender, EventArgs e)
        {
            LoadCategories();

            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEndDate.Value = DateTime.Now;

            if (numTopN.Value < 1) numTopN.Value = 10;

            btnGenerateReport.PerformClick();
        }

        private void LoadCategories()
        {
            var categories = _categoryService.GetAllCategories();
            categories.Insert(0, new Category { Id = 0, CategoryName = "Tümü" });

            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "Id";
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);
                int selectedCategoryId = Convert.ToInt32(cmbCategory.SelectedValue);
                int topN = Convert.ToInt32(numTopN.Value);

                var validSaleIds = _saleRepository.GetAll(x =>
                    x.SaleDate >= startDate &&
                    x.SaleDate <= endDate &&
                    (x.Status == "Depodan Bekleniyor" || x.Status == "Tamamlandı")
                ).Select(x => x.Id).ToList();

                var details = _saleDetailRepository.GetAll(x => validSaleIds.Contains(x.SaleId));

                var groupedData = details.GroupBy(x => x.ProductId).Select(g => new
                {
                    ProductId = g.Key,
                    TotalQuantity = g.Sum(d => d.Quantity),
                    TotalRevenue = g.Sum(d => d.Quantity * d.UnitPrice)
                });

                var products = _productService.GetAllProducts();
                if (selectedCategoryId != 0)
                {
                    products = products.Where(p => p.CategoryId == selectedCategoryId).ToList();
                }

                var reportData = (from g in groupedData
                                  join p in products on g.ProductId equals p.Id
                                  orderby g.TotalQuantity descending
                                  select new
                                  {
                                      Barkod = p.Barcode,
                                      UrunAdi = p.ProductName,
                                      Kategori = _categoryService.GetCategoryById(p.CategoryId)?.CategoryName,
                                      SatilanAdet = g.TotalQuantity,
                                      Ciro = g.TotalRevenue
                                  }).Take(topN).ToList();

                var finalData = reportData.Select((item, index) => new
                {
                    Sira = index + 1,
                    Barkod = item.Barkod,
                    UrunAdi = item.UrunAdi,
                    Kategori = item.Kategori,
                    SatilanAdet = item.SatilanAdet,
                    Ciro = item.Ciro
                }).ToList();

                dgvTopProducts.DataSource = finalData;

                int totalQuantity = finalData.Sum(x => x.SatilanAdet);
                decimal totalRevenue = finalData.Sum(x => x.Ciro);

                lblTotalQuantity.Text = $"Listelenen Toplam Satış: {totalQuantity} Adet";
                lblTotalRevenue.Text = $"Listelenen Toplam Ciro: {totalRevenue:N2} ₺";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor oluşturulurken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
