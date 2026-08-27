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
    public partial class TedarikHareketReportForm : Form
    {
        public TedarikHareketReportForm()
        {
            InitializeComponent();
        }

        private SupplierManager _supplierService = new SupplierManager();
        private ProductManager _productService = new ProductManager();
        private void TedarikHareketReportForm_Load(object sender, EventArgs e)
        {
            LoadSuppliersToComboBox();

            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEndDate.Value = DateTime.Now;

            btnGenerateReport.PerformClick();
        }

        private void LoadSuppliersToComboBox()
        {
            List<Supplier> suppliers = _supplierService.GetAllSuppliers();

            suppliers.Insert(0, new Supplier { Id = 0, CompanyName = "Tümü" });

            cmbSupplierFilter.DataSource = suppliers;
            cmbSupplierFilter.DisplayMember = "CompanyName";
            cmbSupplierFilter.ValueMember = "Id";
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);

                int selectedSupplierId = Convert.ToInt32(cmbSupplierFilter.SelectedValue);

                var transactions = _supplierService.GetTransactionsByFilter(startDate, endDate, selectedSupplierId);

                var reportData = transactions.Select(t => new
                {
                    IslemTarihi = t.TransactionDate.ToString("dd.MM.yyyy HH:mm"),
                    Firma = _supplierService.GetSupplierById(t.SupplierId)?.CompanyName,
                    Barkod = _productService.GetProductById(t.ProductId)?.Barcode,
                    UrunAdi = _productService.GetProductById(t.ProductId)?.ProductName,
                    Adet = t.Quantity
                }).ToList();

                dgvReport.DataSource = reportData;

                lblTotalTransaction.Text = $"Toplam İşlem: {reportData.Count}";
                lblTotalItems.Text = $"Alınan Toplam Ürün: {reportData.Sum(x => x.Adet)} Adet";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor oluşturulurken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
