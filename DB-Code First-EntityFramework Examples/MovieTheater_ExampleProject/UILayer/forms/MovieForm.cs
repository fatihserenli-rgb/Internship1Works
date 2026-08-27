using BusinessLogicLayer.Service;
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

namespace UILayer.forms
{
    public partial class MovieForm : Form
    {
        public MovieForm()
        {
            InitializeComponent();
        }

        MovieService movieService = new MovieService();

        private void MovieForm_Load(object sender, EventArgs e)
        {
            cmbSelectCategory.DisplayMember = "CategoryName";
            cmbSelectCategory.ValueMember = "ID";
            cmbSelectCategory.DataSource = movieService.GetAllCategories();

            label4.Text = cmbSelectCategory.Items.Count.ToString();
        }
        private void btnAllMovies_Click(object sender, EventArgs e)
        {
            var movies = movieService.GetAllMovies();
            FillListView(movies);
        }

        private void btnMyTopFive_Click(object sender, EventArgs e)
        {
            var movies = movieService.MyTopFive();
            FillListView(movies);
        }

        private void btnSerialMovies_Click(object sender, EventArgs e)
        {
            var movies = movieService.SerialMovies();
            FillListView(movies);
        }

        private void btnWatchBeforeDie_Click(object sender, EventArgs e)
        {
            var movies = movieService.WatchBeforeDie();
            FillListView(movies);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                OrderHelper(true);
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                OrderHelper(false);
            }
        }

        private void cmbSelectCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int categoryId = Convert.ToInt32(cmbSelectCategory.SelectedValue);
            var movies = movieService.ListByCategory(categoryId);
            FillListView(movies);
        }

        private void OrderHelper(bool asc)
        {
            List<Movie> movies = new List<Movie>();
            foreach (ListViewItem item in listView1.Items)
            {
                Movie movie = (Movie)item.Tag;
                movies.Add(movie);
            }
            if (asc)
            {
                movies = movies.OrderBy(x => x.Duration).ToList();
            }
            else
            {
                movies = movies.OrderByDescending(x => x.Duration).ToList();
            }

            FillListView(movies);
        }
        private void FillListView(List<Movie> movies)
        {
            listView1.Items.Clear();

            foreach (Movie m in movies)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = m.ID.ToString();
                lvi.SubItems.Add(m.MovieName);
                lvi.SubItems.Add(m.Description);
                lvi.SubItems.Add(m.Duration.ToString());
                lvi.Tag = m;
                listView1.Items.Add(lvi);
            }

            label3.Text = listView1.Items.Count.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var movies = movieService.SearchMovieByName(txtSearch.Text);
            FillListView(movies);
        }
    }
}
