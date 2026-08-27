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
    public partial class MovieDirectionForm : Form
    {
        public MovieDirectionForm()
        {
            InitializeComponent();
        }

        private MovieService movieService = new MovieService();
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int duration = Convert.ToInt32(textBox2.Text);
                string name = Convert.ToString(textBox1.Text);
                string description = Convert.ToString(textBox3.Text);
                string result = movieService.AddMovie(name, duration, description);
                FillListView(movieService.GetAllMovies());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Duration bir sayı olmalıdır.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var movies = movieService.GetAllMovies();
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
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {
            var movies = movieService.SearchMovieByName(textBox10.Text);
            FillListView(movies);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox8.Text);
                string result = movieService.DeleteMovie(id);
                FillListView(movieService.GetAllMovies());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("MovieID cannot be blank and must be an integer.!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox4.Text);
                int duration = Convert.ToInt32(textBox6.Text);
                string name = Convert.ToString(textBox5.Text);
                string description = Convert.ToString(textBox7.Text);
                string result = movieService.UpdateMovie(id, name, duration, description);
                FillListView(movieService.GetAllMovies());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("MovieID and duration cannot be blank and must be an integer.!");
            }
        }
    }
}
