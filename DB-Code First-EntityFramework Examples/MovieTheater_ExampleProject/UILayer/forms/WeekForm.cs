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
    public partial class WeekForm : Form
    {
        public WeekForm()
        {
            InitializeComponent();
        }

        private WeekService weekService = new WeekService();

        private void button4_Click(object sender, EventArgs e)
        {
            FillListView(weekService.GetAllWeeks());
        }

        private void FillListView(List<Week> weeks)
        {
            listView1.Items.Clear();
            foreach (Week w in weeks)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = w.ID.ToString();
                lvi.SubItems.Add(w.WeekName.ToString());
                lvi.SubItems.Add(w.WeekFirstDay.ToString());
                lvi.SubItems.Add(w.WeekLastDay.ToString());
                lvi.Tag = w;
                listView1.Items.Add(lvi);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string result = weekService.AddWeek(textBox7.Text, dateTimePicker1.Value, dateTimePicker2.Value);
            FillListView(weekService.GetAllWeeks());
            MessageBox.Show(result);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox1.Text);
                string result = weekService.UpdateWeek(id, textBox2.Text, dateTimePicker1.Value, dateTimePicker2.Value);
                FillListView(weekService.GetAllWeeks());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Id can't be null and must be int");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(textBox3.Text);
                string result = weekService.DeleteWeek(id);
                FillListView(weekService.GetAllWeeks());
                MessageBox.Show(result);
            }
            catch
            {
                MessageBox.Show("Id can't be null and must be int");
            }
        }
    }
}
