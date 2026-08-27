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
    public partial class TedarikciYonetimForm : Form
    {
        public TedarikciYonetimForm()
        {
            InitializeComponent();
        }

        private SupplierManager _supplierService = new SupplierManager();
        private ProductManager _productService = new ProductManager();

        private int _selectedSupplierId = 0;
        private void TedarikciYonetimForm_Load(object sender, EventArgs e)
        {
            groupBox2.Visible = false;
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            var suppliers = _supplierService.GetAllSuppliers();
            dgvSuppliers.DataSource = suppliers;

            if (dgvSuppliers.Columns["Id"] != null)
                dgvSuppliers.Columns["Id"].Visible = false;

            dgvSuppliers.ReadOnly = true;
            dgvSuppliers.AllowUserToAddRows = false;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text) || string.IsNullOrWhiteSpace(txtContactName.Text))
            {
                MessageBox.Show("Lütfen Firma Adı ve Yetkili Kişi alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Supplier newSupplier = new Supplier
                {
                    CompanyName = txtCompanyName.Text.Trim(),
                    ContactName = txtContactName.Text.Trim(),
                    Phone = mskPhone.Text
                };

                _supplierService.AddSupplier(newSupplier);

                MessageBox.Show("Yeni tedarikçi sisteme eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtCompanyName.Clear();
                txtContactName.Clear();
                mskPhone.Clear();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz tedarikçiyi listeden seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Supplier selectedSupplier = dgvSuppliers.CurrentRow.DataBoundItem as Supplier;

            if (selectedSupplier != null)
            {
                _selectedSupplierId = selectedSupplier.Id;

                txtSelectedCompanyName.Text = selectedSupplier.CompanyName;
                txtSelectedContactName.Text = selectedSupplier.ContactName;
                SelectedmskPhone.Text = selectedSupplier.Phone;

                groupBox2.Visible = true;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedSupplierId == 0) return;

            try
            {
                Supplier supplierToUpdate = _supplierService.GetSupplierById(_selectedSupplierId);

                if (supplierToUpdate != null)
                {
                    supplierToUpdate.CompanyName = txtSelectedCompanyName.Text.Trim();
                    supplierToUpdate.ContactName = txtSelectedContactName.Text.Trim();
                    supplierToUpdate.Phone = SelectedmskPhone.Text;

                    _supplierService.UpdateSupplier(supplierToUpdate);

                    MessageBox.Show("Tedarikçi bilgileri güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    groupBox2.Visible = false;
                    _selectedSupplierId = 0;
                    LoadSuppliers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            groupBox2.Visible = false;
            _selectedSupplierId = 0;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null) return;

            Supplier selectedSupplier = dgvSuppliers.CurrentRow.DataBoundItem as Supplier;

            if (selectedSupplier != null)
            {
                bool hasProducts = _productService.GetAllProducts().Any(p => p.SupplierId == selectedSupplier.Id);

                bool hasTransactions = _supplierService.HasTransactions(selectedSupplier.Id);

                if (hasProducts || hasTransactions)
                {
                    MessageBox.Show($"DİKKAT: '{selectedSupplier.CompanyName}' firması silinemez!\n\nBu firmaya ait sistemde kayıtlı ürünler veya geçmiş mal alım faturaları bulunmaktadır.",
                                    "Güvenlik İhlali - Veri Bütünlüğü",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return;
                }

                DialogResult dialog = MessageBox.Show($"'{selectedSupplier.CompanyName}' firmasını sistemden kalıcı olarak silmek istediğinize emin misiniz?",
                                                      "Silme Onayı",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (dialog == DialogResult.Yes)
                {
                    try
                    {
                        _supplierService.DeleteSupplier(selectedSupplier);
                        MessageBox.Show("Tedarikçi başarıyla silindi.", "İşlem Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (_selectedSupplierId == selectedSupplier.Id)
                        {
                            groupBox2.Visible = false;
                            _selectedSupplierId = 0;
                        }

                        LoadSuppliers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
