using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_McMan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private String Menu = "";
        private String Dimension = "";
        private List<String> Extras = new List<string>();

        private List<String> MenuOrders = new List<string>();
        private List<String> DimensionOrders = new List<string>();
        private List<String> ExtraOrders = new List<string>();
        private List<String> QuantityOrders = new List<string>();
        private List<String> PriceOrders = new List<string>();

        private int MenuCost = 0;
        private int Quantity = 0;
        private int OrderCost = 0;
        private int Revenue = 0;
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if(cmbMenu.SelectedItem == null)
            {
                MessageBox.Show("Önce menüden bir burger tipi seçmelisin!");
                return;
            }
            if(nudQuantity.Value <= 0)
            {
                MessageBox.Show("Sipariş adedi 0 dan büyük olmalıdır.");
                return;
            } else
            {
                Quantity = Convert.ToInt32(nudQuantity.Value);
            }
            int DimesionCost = 0;
            if (rbSmall.Checked)
            {
                Dimension = "Small";
                DimesionCost = 0;
            }
            else if (rbMiddle.Checked)
            {
                Dimension = "Middle";
                DimesionCost = 3;
            }
            else if (rbLarge.Checked)
            {
                Dimension = "Large";
                DimesionCost = 5;
            }
            else
            {
                MessageBox.Show("Small-Medium-Large seçeneklerinden birisi seçili olmalıdır!");
                return;
            }

            int total = MenuCost + DimesionCost + (2*Extras.Count);
            total *= Quantity;

            String toLst = Menu + " " + Dimension + " (";
            String Extra = "";
            foreach(var item in Extras) { Extra += item + " "; }
            toLst += Extra;
            toLst += ") " + Convert.ToString(Quantity) + " Adet " + Convert.ToString(total) + " TL";

            listBox1.Items.Add(toLst);

            MenuOrders.Add(Menu);
            DimensionOrders.Add(Dimension);
            ExtraOrders.Add(Extra);
            QuantityOrders.Add(Quantity.ToString());
            PriceOrders.Add(total.ToString());

            OrderCost += total;
            lblListAmount.Text = Convert.ToString(OrderCost);
        }

        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(cmbMenu.SelectedIndex)
            {
                case 0: Menu = "Whooper"; MenuCost = 25; break;
                case 1: Menu = "Steak House"; MenuCost = 35; break;
                case 2: Menu = "Chicken Burger"; MenuCost = 20; break;
            }
        }

        private void UpdateExtras(bool State, String ExtraName)
        {
            if (State)
            {
                Extras.Add(ExtraName);
            }
            else
            {
                Extras.Remove(ExtraName);
            }
        }

        private void chkRanch_CheckedChanged(object sender, EventArgs e)
        {
            UpdateExtras(chkRanch.Checked,"Ranch");
        }

        private void chkKetcap_CheckedChanged(object sender, EventArgs e)
        {
            UpdateExtras(chkKetcap.Checked, "Ketchup");
        }

        private void chkChaddar_CheckedChanged(object sender, EventArgs e)
        {
            UpdateExtras(chkChaddar.Checked, "Chaddar");
        }

        private void chkMayonez_CheckedChanged(object sender, EventArgs e)
        {
            UpdateExtras(chkMayonez.Checked, "Mayonnaise");
        }

        private void chkBufalo_CheckedChanged(object sender, EventArgs e)
        {
            UpdateExtras(chkBufalo.Checked, "Buffalo");
        }

        private void chkSMayonez_CheckedChanged(object sender, EventArgs e)
        {
            UpdateExtras(chkSMayonez.Checked, "Garlic Mayonnasise");
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            DialogResult dialogresult = MessageBox.Show($"Your order quantity: {MenuOrders.Count}\nTotal amount you have to pay: {OrderCost}","Order Information" ,MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogresult == DialogResult.No) return;
            Revenue += OrderCost;
            OrderCost = 0;

            lblLstViewAmount.Text = Revenue.ToString();

            listView1.View = View.Details;

            for (int i = 0; i < MenuOrders.Count; i++)
            {
                ListViewItem satir = new ListViewItem(MenuOrders[i]);
                satir.SubItems.Add(DimensionOrders[i]);
                satir.SubItems.Add(ExtraOrders[i]);
                satir.SubItems.Add(QuantityOrders[i].ToString());
                satir.SubItems.Add(PriceOrders[i].ToString());

                listView1.Items.Add(satir);
            }
            MenuOrders.Clear();
            DimensionOrders.Clear();
            ExtraOrders.Clear();
            QuantityOrders.Clear();
            PriceOrders.Clear();

            lblListAmount.Text = "0 TL";
            listBox1.Items.Clear();

        }
    }
}
