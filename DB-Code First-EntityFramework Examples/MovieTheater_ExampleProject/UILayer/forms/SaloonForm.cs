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
using BusinessLogicLayer.Service;

namespace UILayer.forms
{
    public partial class SaloonForm : Form
    {
        public SaloonForm()
        {
            InitializeComponent();
        }

        private SaloonService saloonService = new SaloonService();
        private void btnBringSessions_Click(object sender, EventArgs e)
        {
            FillListView(saloonService.GetAllSaloons());
        }

        private void FillListView(List<Saloon> saloons)
        {
            listView1.Items.Clear();
            foreach (Saloon s in saloons)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = s.ID.ToString();
                lvi.SubItems.Add(s.SaloonName);
                lvi.SubItems.Add(s.Capacity.ToString());
                lvi.Tag = s;
                listView1.Items.Add(lvi);
            }
        }

        private void btnAddSaloon_Click(object sender, EventArgs e)
        {
            try
            {
                short capacity = Convert.ToInt16(textBox3.Text);
                string result = saloonService.AddSaloon(textBox1.Text, capacity);
                FillListView(saloonService.GetAllSaloons());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Capacity cant be null and must be int");
            }

        }

        private void btnDeleteSaloon_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox2.Text);
                string result = saloonService.DeleteSaloon(id);
                FillListView(saloonService.GetAllSaloons());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Id cant be null and must be int");
            }
        }

        private void btnUpdateSaloon_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox5.Text);
                short capacity = Convert.ToInt16(textBox6.Text);
                string result = saloonService.UpdateSaloon(id, textBox4.Text, capacity);
                FillListView(saloonService.GetAllSaloons());
                MessageBox.Show(result);
            } catch
            {
                MessageBox.Show("Id and Capacity cant be null and must be int");
            }
        }
    }
}
