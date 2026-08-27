using DataAccessLayer.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogicLayer.Service;
using DataAccessLayer.Entity;
namespace UILayer.forms
{
    public partial class CategoryForm : Form
    {
        public CategoryForm()
        {
            InitializeComponent();
        }

        private CategoryService categoryService = new CategoryService();
        private void btnBringCategories_Click(object sender, EventArgs e)
        {
            FillListView(categoryService.GetAllCategories());
        }

        private void FillListView(List<Category> categories)
        {
            listView1.Items.Clear();
            foreach (Category c in categories)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = c.ID.ToString();
                lvi.SubItems.Add(c.CategoryName);
                lvi.Tag = c;
                listView1.Items.Add(lvi);
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string result = categoryService.AddCategory(name);
            FillListView(categoryService.GetAllCategories());
            MessageBox.Show(result);
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox2.Text);
                string result = categoryService.DeleteCategory(id);
                FillListView(categoryService.GetAllCategories());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Id can't be null and must be int");
            }
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox5.Text);
                string result = categoryService.UpdateCategory(id, textBox4.Text);
                FillListView(categoryService.GetAllCategories());
                MessageBox.Show(result);

            }
            catch
            {
                MessageBox.Show("Id can't be null and must be int");
            }
        }
    }
}
