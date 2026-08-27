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
using Teknoroma.Business.Concrete;

namespace UILayer.Forms
{
    public partial class StokTakipRaporForm : Form
    {
        public StokTakipRaporForm()
        {
            InitializeComponent();
        }

        private ProductManager _productService = new ProductManager();
        private CategoryManager _categoryService = new CategoryManager();
        private void StokTakipRaporForm_Load(object sender, EventArgs e)
        {
            LoadCategories();

            dgvStockReport.CellFormatting += DgvStockReport_CellFormatting;

            btnFilter.PerformClick();
        }

        private void LoadCategories()
        {
            var categories = _categoryService.GetAllCategories();

            categories.Insert(0, new Category { Id = 0, CategoryName = "Tümü" });

            cmbCategoryFilter.DataSource = categories;
            cmbCategoryFilter.DisplayMember = "CategoryName";
            cmbCategoryFilter.ValueMember = "Id";
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                var products = _productService.GetAllProducts();

                int selectedCategoryId = Convert.ToInt32(cmbCategoryFilter.SelectedValue);
                if (selectedCategoryId != 0)
                {
                    products = products.Where(x => x.CategoryId == selectedCategoryId).ToList();
                }

                string searchText = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(searchText))
                {
                    products = products.Where(x => x.ProductName.ToLower().Contains(searchText) ||
                                                   x.Barcode.Contains(searchText)).ToList();
                }

                if (chkCriticalStock.Checked)
                {
                    products = products.Where(x => x.UnitsInStock <= 10).ToList();
                }

                var reportData = products.Select(p => new
                {
                    Barkod = p.Barcode,
                    UrunAdi = p.ProductName,
                    Kategori = _categoryService.GetCategoryById(p.CategoryId)?.CategoryName,
                    Stok = p.UnitsInStock,
                    BirimFiyat = p.UnitPrice,
                    Durum = p.UnitsInStock <= 10 ? "KRİTİK SEVİYE" : "Yeterli",
                    ToplamDeger = p.UnitsInStock * p.UnitPrice
                }).OrderBy(x => x.Stok).ToList();

                dgvStockReport.DataSource = reportData;

                lblTotalProducts.Text = $"Toplam Ürün Çeşidi: {reportData.Count} Kalem";

                int totalItems = reportData.Count > 0 ? reportData.Sum(x => x.Stok) : 0;
                decimal totalValue = reportData.Count > 0 ? reportData.Sum(x => x.ToplamDeger) : 0;

                lblTotalItems.Text = $"Depodaki Toplam Adet: {totalItems}";
                lblTotalStockValue.Text = $"Tahmini Depo Değeri: {totalValue:N2} ₺";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stoklar listelenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvStockReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvStockReport.Columns[e.ColumnIndex].Name == "Stok")
            {
                if (e.Value != null)
                {
                    int stokMiktari = Convert.ToInt32(e.Value);

                    if (stokMiktari <= 10)
                    {
                        dgvStockReport.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                        dgvStockReport.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkRed;
                        dgvStockReport.Rows[e.RowIndex].DefaultCellStyle.Font = new Font(dgvStockReport.Font, FontStyle.Bold);
                    }
                    else
                    {
                        dgvStockReport.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                        dgvStockReport.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                        dgvStockReport.Rows[e.RowIndex].DefaultCellStyle.Font = new Font(dgvStockReport.Font, FontStyle.Regular);
                    }
                }
            }
        }
    }
}
