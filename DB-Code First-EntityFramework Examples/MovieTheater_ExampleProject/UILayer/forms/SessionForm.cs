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
    public partial class SessionForm : Form
    {
        public SessionForm()
        {
            InitializeComponent();
        }

        private SessionService sessionService = new SessionService();
        private void button1_Click(object sender, EventArgs e)
        {
            FillListView(sessionService.GetAllSessions());
        }

        private void FillListView(List<Session> saloons)
        {
            listView1.Items.Clear();
            foreach (Session s in saloons)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = s.ID.ToString();
                lvi.SubItems.Add(s.Duration.ToString());
                lvi.Tag = s;
                listView1.Items.Add(lvi);
            }
        }

        private void btnAddSaloon_Click(object sender, EventArgs e)
        {
            string result = sessionService.AddSession(textBox3.Text);
            FillListView(sessionService.GetAllSessions());
            MessageBox.Show(result);
        }

        private void btnDeleteSaloon_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox2.Text);
                string result = sessionService.DeleteSession(id);
                FillListView(sessionService.GetAllSessions());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Id can't be null and must be int");
            }
        }

        private void btnUpdateSaloon_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox5.Text);
                string result = sessionService.UpdateSession(id, textBox4.Text);
                FillListView(sessionService.GetAllSessions());
                MessageBox.Show(result);
            } catch
            {
                MessageBox.Show("Id can't be null and must be int");
            }
        }
    }
}
