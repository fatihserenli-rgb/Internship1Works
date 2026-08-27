using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WFA_DBFirst.northwind;

namespace WFA_DBFirst
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string[] ValidUserNames = { "member" };
        private string[] ValidPassword = {"member"};
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string UserName = textBox1.Text;
            string Password = textBox2.Text;

            NORTHWNDEntities ent = new NORTHWNDEntities();
            User user = new User();
            user = ent.Users.Include(i=> i.Role).Where(x => x.UserName == UserName && x.Password == Password).FirstOrDefault();
            if (user != null)
            {
                var role = ent.Roles.Where(x => user.RoleID == x.RoleID).FirstOrDefault();
                Form2 form2 = new Form2(role);
                form2.Show();
                this.Hide();
            } else
            {
                MessageBox.Show("Kullanı adı veya şifre geçersiz!");
            }
        }
    }
}
