using EF_CodeFirst.ORM.Context;
using EF_CodeFirst.ORM.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EF_CodeFirst
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        ProjectContext db = new ProjectContext();
        private void Form1_Load(object sender, EventArgs e)
        {
            /*
             1- Db First => Elimizde hali hazırda veri tabanı varsa ve bu veritabanının yansımasını (ORM) projeye çekmek istediğimizde kullanmış olduğumuz bir yaklaşımdır.
            2- Code First => Elimizde herhangi bir veritabanı bulunmuyorsa ve veritabanını kendimiz oluşturmak istiyorsak bu durumda CodeFirst yaklaşımı kullanabiliriz.
             */

          
            
            
        }
    }
}
