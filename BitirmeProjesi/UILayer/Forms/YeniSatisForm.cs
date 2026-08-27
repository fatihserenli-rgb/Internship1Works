using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TcmbKurUygulamasi;
using Teknoroma.Business.Concrete;

namespace UILayer.Forms
{
    public partial class YeniSatisForm : Form
    {
        public YeniSatisForm(User user)
        {
            InitializeComponent();
            _user = user;
        }

        private ProductManager _productService = new ProductManager();
        private CustomerManager _customerService = new CustomerManager();
        private SaleManager _saleService = new SaleManager();

        private User _user;

        private BindingList<SaleCartItem> _cart = new BindingList<SaleCartItem>();

        private Customer _selectedCustomer = null;
        private void YeniSatisForm_Load(object sender, EventArgs e)
        {
            dgvCart.DataSource = _cart;
            dgvCart.AllowUserToAddRows = false;

            lblTotalAmount.Text = "0.00 TL";

            if(_user.Role.RoleName == "Mobil Satış") cmbKasa.Visible = false;
        }

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            string tcNo = txtTcNo.Text.Trim();
            if (string.IsNullOrEmpty(tcNo))
            {
                MessageBox.Show("Lütfen TC Kimlik Numarası giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedCustomer = _customerService.GetCustomerByIdentityNumber(tcNo);

            if (_selectedCustomer != null)
            {
                textBox2.Text = _selectedCustomer.FirstName;
                textBox3.Text = _selectedCustomer.LastName;
                textBox4.Text = _selectedCustomer.Age.ToString();
                textBox5.Text = _selectedCustomer.Gender;
            }
            else
            {
                MessageBox.Show("Müşteri bulunamadı. TC kimlik numarasınu kontrol edin veya sisteme yeni müşteri eklemeyi deneyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _selectedCustomer = null;
            }
        }



        private async void CalculateTotal()
        {
            var service = new TcmbKurService();
            var (usd, eur) = await service.GetUsdAndEurRatesAsync();
            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N2} TL";
            label17.Text = Math.Round(total / usd.ForexBuying).ToString();
            label18.Text = Math.Round(total / eur.ForexBuying).ToString();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            string barcode = txtBarcode.Text.Trim();
            int quantity = Convert.ToInt32(numQuantity.Value);

            if (string.IsNullOrEmpty(barcode) || quantity <= 0)
            {
                MessageBox.Show("Geçerli bir barkod ve adet giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Product product = _productService.GetProductByBarcode(barcode);

                int alreadyInCartCount = _cart.Where(x => x.ProductId == product.Id).Sum(x => x.Quantity);
                if (product.UnitsInStock < (alreadyInCartCount + quantity))
                {
                    MessageBox.Show($"Stok yetersiz! Depoda sadece {product.UnitsInStock} adet var.", "Stok Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var existingItem = _cart.FirstOrDefault(x => x.ProductId == product.Id);
                if (existingItem != null)
                {
                    existingItem.Quantity += quantity;
                    _cart.ResetBindings();
                }
                else
                {
                    _cart.Add(new SaleCartItem
                    {
                        ProductId = product.Id,
                        Barcode = product.Barcode,
                        ProductName = product.ProductName,
                        Quantity = quantity,
                        UnitPrice = product.UnitPrice
                    });
                }

                CalculateTotal();

                txtBarcode.Clear();
                numQuantity.Value = 1;
                txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                string tcNo = textBox10.Text.Trim();
                string firstName = textBox9.Text.Trim();
                string lastName = textBox8.Text.Trim();
                int age = Convert.ToInt32(textBox7.Text);
                string gender = textBox6.Text.Trim();

                if (string.IsNullOrEmpty(tcNo) || string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                {
                    MessageBox.Show("Lütfen zorunlu alanları (TC, Ad, Soyad) doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Customer newCustomer = new Customer
                {
                    IdentityNumber = tcNo,
                    FirstName = firstName,
                    LastName = lastName,
                    Age = age,
                    Gender = gender,
                };

                _customerService.AddCustomer(newCustomer);

                _selectedCustomer = newCustomer;
                textBox2.Text = _selectedCustomer.FirstName;
                textBox3.Text = _selectedCustomer.LastName;
                textBox4.Text = _selectedCustomer.Age.ToString();
                textBox5.Text = _selectedCustomer.Gender;

                MessageBox.Show("Müşteri başarıyla eklendi ve kasaya seçildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox10.Clear();
                textBox9.Clear();
                textBox8.Clear();
                textBox7.Clear();
                textBox6.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                int productId = Convert.ToInt32(dgvCart.SelectedRows[0].Cells["ProductId"].Value);
                var itemToRemove = _cart.FirstOrDefault(x => x.ProductId == productId);
                if (itemToRemove != null)
                {
                    _cart.Remove(itemToRemove);
                    CalculateTotal();
                }
            }
            else
            {
                MessageBox.Show("Lütfen sepetten çıkarmak için bir ürün seçiniz. (Satırın tamamını seçtiğinizden emin olun)", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSaleComplete_Click(object sender, EventArgs e)
        {
            if (cmbKasa.Visible && cmbKasa.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen satışı tamamlamadan önce işlem yapılan kasayı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_cart.Count == 0)
            {
                MessageBox.Show("Sepette satılacak ürün yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedCustomer == null)
            {
                MessageBox.Show("Lütfen satışı tamamlamadan önce bir müşteri seçin veya sisteme ekleyin.", "Müşteri Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Sale newSale = new Sale
                {
                    CustomerId = _selectedCustomer.Id,
                    UserId = _user.Id,
                    SaleDate = DateTime.Now,
                    RegisterNumber = (cmbKasa.Visible) ? cmbKasa.SelectedItem.ToString() : "Cep Satışı",
                    Status = (_user.Role.RoleName == "Kasa Satış") ? "Depodan Bekleniyor" : "Kasada Onay Bekliyor",
                    SaleDetails = new System.Collections.Generic.List<SaleDetail>()
                };

                foreach (var item in _cart)
                {

                    newSale.SaleDetails.Add(new SaleDetail
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    });
                }

                _saleService.CreateSale(newSale);

                MessageBox.Show("Satış başarıyla tamamlandı! Fatura kesildi ve stoklar düşüldü.", "Satış Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _cart.Clear();
                _selectedCustomer = null;
                txtTcNo.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                CalculateTotal();
            }
            catch (Exception ex)
            {
                string gercekHata = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show(gercekHata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class SaleCartItem
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get { return Quantity * UnitPrice; } }
    }
}
