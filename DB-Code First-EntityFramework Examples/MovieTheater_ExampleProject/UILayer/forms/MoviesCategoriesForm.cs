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
    public partial class MoviesCategoriesForm : Form
    {
        public MoviesCategoriesForm()
        {
            InitializeComponent();
        }

        private MoviesCategoryService service = new MoviesCategoryService();
        private void button1_Click(object sender, EventArgs e)
        {
            FillListView(service.GetAllMoviesCategories());
        }

        private void FillListView(List<MoviesCategory> moviesCategories)
        {
            listView1.Items.Clear();
            foreach (MoviesCategory mc in moviesCategories)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = mc.ID.ToString();
                lvi.SubItems.Add(mc.MovieId.ToString());
                lvi.SubItems.Add(mc.CategoryId.ToString());
                lvi.Tag = mc;
                listView1.Items.Add(lvi);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int movieid = Convert.ToInt32(textBox1.Text);
                int categoryID = Convert.ToInt32(textBox3.Text);
                string result = service.AddMoviesCategory(movieid, categoryID);
                FillListView(service.GetAllMoviesCategories());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Ids can't be null and must be int");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox2.Text);
                string result = service.DeleteMoviesCategory(id);
                FillListView(service.GetAllMoviesCategories());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Id can't be null and must be int");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox5.Text);
                int movieid = Convert.ToInt32(textBox4.Text);
                int categoryid = Convert.ToInt32(textBox6.Text);
                string result = service.UpdateMoviesCategory(id, movieid, categoryid);
                FillListView(service.GetAllMoviesCategories());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Ids can't be null and must be int");
            }
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            foreach (ListViewItem lvi in listView1.Items)
            {
                MoviesCategory mc = (MoviesCategory)lvi.Tag;
                mc = service.GetDetailedMoviesCategory(mc.ID);
                ListViewItem lvi2 = new ListViewItem();

                lvi2.Text = mc.ID.ToString();

                lvi2.SubItems.Add(mc.MovieId.ToString());
                int movieId = (int)mc.MovieId;
                lvi2.SubItems.Add(mc.Movie.MovieName);

                lvi2.SubItems.Add(mc.CategoryId.ToString());
                int categoryId = (int)mc.CategoryId;
                lvi2.SubItems.Add(mc.Category.CategoryName);

                listView2.Items.Add(lvi2);
            }
        }
    }
}
