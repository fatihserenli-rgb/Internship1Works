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
    public partial class ProductManagement : Form
    {
        public ProductManagement()
        {
            InitializeComponent();
        }

        private ProductManager _productService = new ProductManager();
        private CategoryManager _categoryService = new CategoryManager();
        private SupplierManager _supplierService = new SupplierManager();
        private int _selectedProductId = 0;
        private void ProductManagement_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadSuppliers();
            LoadProducts();

        }
        private void LoadCategories()
        {
            cmbKategori.DataSource = _categoryService.GetAllCategories();
            cmbKategori.DisplayMember = "CategoryName";
            cmbKategori.ValueMember = "Id";
        }

        private void LoadSuppliers()
        {
            cmbTetarikci.DataSource = _supplierService.GetAllSuppliers();
            cmbTetarikci.DisplayMember = "CompanyName";
            cmbTetarikci.ValueMember = "Id";
        }

        private void LoadProducts()
        {
            dataGridView1.DataSource = _productService.GetAllProducts();

            dataGridView1.Columns["Category"].Visible = false;
            dataGridView1.Columns["Supplier"].Visible = false;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                _selectedProductId = Convert.ToInt32(row.Cells["Id"].Value);

                cmbKategori.SelectedValue = row.Cells["CategoryId"].Value;
                cmbTetarikci.SelectedValue = row.Cells["SupplierId"].Value;
                txtBarkod.Text = row.Cells["Barcode"].Value.ToString();
                txtUrunadi.Text = row.Cells["ProductName"].Value.ToString();
                nudFiyat.Value = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
                nudStokadedi.Value = Convert.ToDecimal(row.Cells["UnitsInStock"].Value);
                nudStokSeviyesi.Value = Convert.ToDecimal(row.Cells["CriticalStockLevel"].Value);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            _selectedProductId = 0;

            txtBarkod.Clear();
            txtUrunadi.Clear();

            nudFiyat.Value = 0;
            nudStokadedi.Value = 0;
            nudStokSeviyesi.Value = 0;

            cmbKategori.SelectedIndex = -1;
            cmbTetarikci.SelectedIndex = -1;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Product newProduct = new Product
                {
                    CategoryId = Convert.ToInt32(cmbKategori.SelectedValue),
                    SupplierId = Convert.ToInt32(cmbTetarikci.SelectedValue),
                    Barcode = txtBarkod.Text,
                    ProductName = txtUrunadi.Text,
                    UnitPrice = nudFiyat.Value,
                    UnitsInStock = Convert.ToInt32(nudStokadedi.Value),
                    CriticalStockLevel = Convert.ToInt32(nudStokSeviyesi.Value)
                };

                _productService.AddProduct(newProduct);
                MessageBox.Show("Ürün başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadProducts();
                btnTemizle_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == 0)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Product productToUpdate = _productService.GetProductById(_selectedProductId);

                productToUpdate.CategoryId = Convert.ToInt32(cmbKategori.SelectedValue);
                productToUpdate.SupplierId = Convert.ToInt32(cmbTetarikci.SelectedValue);
                productToUpdate.Barcode = txtBarkod.Text;
                productToUpdate.ProductName = txtUrunadi.Text;
                productToUpdate.UnitPrice = nudFiyat.Value;
                productToUpdate.UnitsInStock = Convert.ToInt32(nudStokadedi.Value);
                productToUpdate.CriticalStockLevel = Convert.ToInt32(nudStokSeviyesi.Value);

                _productService.UpdateProduct(productToUpdate);
                MessageBox.Show("Ürün başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadProducts();
                btnTemizle_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == 0)
            {
                MessageBox.Show("Lütfen silmek için listeden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bu ürünü silmek (pasife almak) istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Product productToDelete = _productService.GetProductById(_selectedProductId);

                    productToDelete.IsActive = false;
                    _productService.UpdateProduct(productToDelete);

                    MessageBox.Show("Ürün başarıyla silindi (pasife alındı)!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadProducts();
                    btnTemizle_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
