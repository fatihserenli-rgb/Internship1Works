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
    public partial class KategoriYonetimiForm : Form
    {
        public KategoriYonetimiForm()
        {
            InitializeComponent();
        }

        private CategoryManager _categoryService = new CategoryManager();
        private ProductManager _productService = new ProductManager();
        private void KategoriYonetimiForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            var categories = _categoryService.GetAllCategories();

            dgvCategories.DataSource = categories;

            if (dgvCategories.Columns["Id"] != null)
            {
                dgvCategories.Columns["Id"].Visible = false;
                dgvCategories.Columns["Products"].Visible = false;
            }

            dgvCategories.ReadOnly = false;
            dgvCategories.AllowUserToAddRows = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewCategoryName.Text))
            {
                MessageBox.Show("Lütfen bir kategori adı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Category newCategory = new Category
                {
                    CategoryName = txtNewCategoryName.Text.Trim(),
                    Description = txtNewDescription.Text.Trim()
                };

                _categoryService.AddCategory(newCategory);

                MessageBox.Show("Yeni kategori başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNewCategoryName.Clear();
                txtNewDescription.Clear();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null) return;

            try
            {
                Category selectedCategory = dgvCategories.CurrentRow.DataBoundItem as Category;

                if (selectedCategory != null)
                {
                    _categoryService.UpdateCategory(selectedCategory);
                    MessageBox.Show("Kategori bilgileri başarıyla güncellendi!", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadCategories();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kategoriyi tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Category selectedCategory = dgvCategories.CurrentRow.DataBoundItem as Category;

            if (selectedCategory != null)
            {
                bool hasProducts = _productService.GetAllProducts().Any(p => p.CategoryId == selectedCategory.Id);

                if (hasProducts)
                {
                    MessageBox.Show($"DİKKAT: '{selectedCategory.CategoryName}' kategorisine ait ürünler bulunmaktadır!\n\nBir kategoriyi silebilmek için önce içindeki ürünleri başka kategoriye taşımalı veya ürünleri silmelisiniz.",
                                    "Güvenlik İhlali - Silinemez",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return;
                }

                DialogResult dialog = MessageBox.Show($"'{selectedCategory.CategoryName}' kategorisini kalıcı olarak silmek istediğinize emin misiniz?",
                                                      "Silme Onayı",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (dialog == DialogResult.Yes)
                {
                    try
                    {
                        _categoryService.DeleteCategory(selectedCategory);
                        MessageBox.Show("Kategori başarıyla silindi.", "İşlem Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCategories();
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
