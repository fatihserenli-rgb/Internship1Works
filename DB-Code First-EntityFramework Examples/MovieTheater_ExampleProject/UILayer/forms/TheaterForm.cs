using BusinessLogicLayer.Service;
using DataAccessLayer.Entity;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace UILayer.forms
{
    public partial class TheaterForm : Form
    {
        public TheaterForm()
        {
            InitializeComponent();
        }

        private TheaterService theaterService = new TheaterService();

        private void button4_Click(object sender, EventArgs e)
        {
            FillListView(theaterService.GetAllTheaters());
        }

        private void FillListView(List<Theater> theaters)
        {
            listView1.Items.Clear();
            foreach (Theater t in theaters)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = t.ID.ToString();
                lvi.SubItems.Add(t.MovieId.ToString());
                lvi.SubItems.Add(t.SaloonId.ToString());
                lvi.SubItems.Add(t.SessionId.ToString());
                lvi.SubItems.Add(t.WeekId.ToString());
                lvi.Tag = t;
                listView1.Items.Add(lvi);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int movieID = Convert.ToInt32(textBox1.Text);
                int saloonID = Convert.ToInt32(textBox2.Text);
                int sessionID = Convert.ToInt32(textBox3.Text);
                int weekID = Convert.ToInt32(textBox4.Text);
                string result = theaterService.AddTheater(movieID, saloonID, sessionID, weekID);
                FillListView(theaterService.GetAllTheaters());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Ids can't be not null and must be int");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox10.Text);
                string result = theaterService.DeleteTheaters(id);
                FillListView(theaterService.GetAllTheaters());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Id can't be not null and must be int");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox9.Text);
                int movieid = Convert.ToInt32(textBox8.Text);
                int saloonid = Convert.ToInt32(textBox7.Text);
                int sessionid = Convert.ToInt32(textBox6.Text);
                int weekid = Convert.ToInt32(textBox5.Text);
                string result = theaterService.UpdateTheaters(id, movieid, saloonid, sessionid, weekid);
                FillListView(theaterService.GetAllTheaters());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Ids can't be not null and must be int");
            }
        }

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            flp.Controls.Clear();

            ListView lv = new ListView();
            lv.Width = flp.Width;
            lv.Height = flp.Height;
            lv.Columns.Add("ThetherID", 175);
            lv.Columns.Add("MovieName", 210);
            lv.Columns.Add("SaloonName", 175);
            lv.Columns.Add("Session", 175);
            lv.Columns.Add("WeekName", 175);
            lv.View = View.Details;
            lv.GridLines = true;

            Theater t = (Theater)listView1.SelectedItems[0].Tag;
            t = theaterService.TheaterDetails(t.ID);

            ListViewItem lvi = new ListViewItem();
            lvi.Text = t.ID.ToString();
            lvi.SubItems.Add(t.Movie.MovieName);
            lvi.SubItems.Add(t.Saloon.SaloonName);
            lvi.SubItems.Add(t.Session.ID.ToString());
            lvi.SubItems.Add(t.Week.WeekName);

            lv.Items.Add(lvi);
            flp.Controls.Add(lv);
        }
    }
}
