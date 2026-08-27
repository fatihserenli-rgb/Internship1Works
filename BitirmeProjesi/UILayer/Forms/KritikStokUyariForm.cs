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
    public partial class KritikStokUyariForm : Form
    {
        public KritikStokUyariForm()
        {
            InitializeComponent();
        }

        private ProductManager _productService = new ProductManager();
        private SupplierManager _supplierService = new SupplierManager();
        private void KritikStokUyariForm_Load(object sender, EventArgs e)
        {
            rdbByManualLevel.CheckedChanged += RadioButtons_CheckedChanged;
            rdbByProductLevel.CheckedChanged += RadioButtons_CheckedChanged;

            numManualThreshold.Enabled = rdbByManualLevel.Checked;

            dgvCriticalStocks.CellFormatting += DgvCriticalStocks_CellFormatting;

            LoadCriticalStocks();
        }

        private void RadioButtons_CheckedChanged(object sender, EventArgs e)
        {
            numManualThreshold.Enabled = rdbByManualLevel.Checked;
            LoadCriticalStocks();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCriticalStocks();
        }

        private void LoadCriticalStocks()
        {
            try
            {
                var allProducts = _productService.GetAllProducts();

                if (rdbByProductLevel.Checked)
                {
                    allProducts = allProducts.Where(p => p.UnitsInStock <= p.CriticalStockLevel).ToList();
                }
                else if (rdbByManualLevel.Checked)
                {
                    int manualLimit = Convert.ToInt32(numManualThreshold.Value);
                    allProducts = allProducts.Where(p => p.UnitsInStock <= manualLimit).ToList();
                }

                var reportData = allProducts.Select(p => new
                {
                    Id = p.Id,
                    Barkod = p.Barcode,
                    UrunAdi = p.ProductName,
                    MevcutStok = p.UnitsInStock,
                    KritikSinir = p.CriticalStockLevel,

                    Fark = p.UnitsInStock - p.CriticalStockLevel,

                    TedarikciId = p.SupplierId,
                    TedarikciFirma = _supplierService.GetSupplierById(p.SupplierId)?.CompanyName
                }).OrderBy(x => x.Fark).ToList();

                dgvCriticalStocks.DataSource = reportData;

                if (dgvCriticalStocks.Columns["Id"] != null) dgvCriticalStocks.Columns["Id"].Visible = false;
                if (dgvCriticalStocks.Columns["TedarikciId"] != null) dgvCriticalStocks.Columns["TedarikciId"].Visible = false;

                lblSupplierInfo.Text = "Tedarikçi bilgisi için tablodan bir ürün seçiniz...";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uyarılar listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCriticalStocks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCriticalStocks.Columns[e.ColumnIndex].Name == "MevcutStok")
            {
                int mevcutStok = Convert.ToInt32(dgvCriticalStocks.Rows[e.RowIndex].Cells["MevcutStok"].Value);
                int kritikSinir = Convert.ToInt32(dgvCriticalStocks.Rows[e.RowIndex].Cells["KritikSinir"].Value);

                if (mevcutStok == 0)
                {
                    dgvCriticalStocks.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.DarkRed;
                    dgvCriticalStocks.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (mevcutStok <= kritikSinir / 2)
                {
                    dgvCriticalStocks.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Orange;
                    dgvCriticalStocks.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
                else
                {
                    dgvCriticalStocks.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                    dgvCriticalStocks.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void dgvCriticalStocks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int tedarikciId = Convert.ToInt32(dgvCriticalStocks.Rows[e.RowIndex].Cells["TedarikciId"].Value);
                var supplier = _supplierService.GetSupplierById(tedarikciId);

                if (supplier != null)
                {
                    lblSupplierInfo.Text = $"Tedarikçi: {supplier.CompanyName} | Yetkili: {supplier.ContactName}";
                }
                else
                {
                    lblSupplierInfo.Text = "Tedarikçi bilgisi bulunamadı.";
                }
            }
        }

        private void btnGoToPurchase_Click(object sender, EventArgs e)
        {
            MalTedarikForm purchaseForm = new MalTedarikForm();

            purchaseForm.MdiParent = this.MdiParent;

            purchaseForm.Show();
        }
    }
}
