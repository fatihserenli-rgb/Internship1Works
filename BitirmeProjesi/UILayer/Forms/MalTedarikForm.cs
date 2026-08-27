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
using TcmbKurUygulamasi;
using Teknoroma.Business.Concrete;

namespace UILayer.Forms
{
    public partial class MalTedarikForm : Form
    {
        public MalTedarikForm()
        {
            InitializeComponent();
        }
        private SupplierManager _supplierService = new SupplierManager();
        private ProductManager _productService = new ProductManager();
        private ExpenseManager _expenseService = new ExpenseManager();

        private BindingList<PurchaseCartItem> _cart = new BindingList<PurchaseCartItem>();
        private void MalTedarikForm_Load(object sender, EventArgs e)
        {
            cmbSupplier.DataSource = _supplierService.GetAllSuppliers();
            cmbSupplier.DisplayMember = "CompanyName";
            cmbSupplier.ValueMember = "Id";

            cmbProduct.DataSource = _productService.GetAllProducts();
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "Id";

            dgvCart.DataSource = _cart;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (numQuantity.Value <= 0 || numTotalCost.Value <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir adet ve tutar giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product selectedProduct = (Product)cmbProduct.SelectedItem;

            if (selectedProduct == null)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _cart.Add(new PurchaseCartItem
            {
                ProductId = selectedProduct.Id,
                ProductName = selectedProduct.ProductName,
                ProductBarcode = selectedProduct.Barcode,
                Quantity = Convert.ToInt32(numQuantity.Value),
                TotalCost = numTotalCost.Value
            });

            numQuantity.Value = 0;
            numTotalCost.Value = 0;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Sepette hiç ürün yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int supplierId = Convert.ToInt32(cmbSupplier.SelectedValue);
                DateTime transactionDate = dtpTransactionDate.Value;
                decimal totalExpenseAmount = 0;

                foreach (var item in _cart) {
                    SupplierTransaction newTransaction = new SupplierTransaction
                    {
                        SupplierId = supplierId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        TransactionDate = transactionDate
                    };

                    _supplierService.AddSupplierTransaction(newTransaction);

                    totalExpenseAmount += item.TotalCost;
                }
                var service = new TcmbKurService();
                var (usd, eur) = await service.GetUsdAndEurRatesAsync();
                Expense newExpense = new Expense
                {
                    ExpenseType = "Tedarikçi Ürün Alımı",
                    Amount = totalExpenseAmount,
                    ExpenseDate = transactionDate,
                    ExchangeRateUSD = usd.ForexBuying,
                    ExchangeRateEUR = eur.ForexBuying
                };
                _expenseService.AddExpense(newExpense);

                MessageBox.Show("Mal alımı başarıyla tamamlandı. Stoklar artırıldı ve muhasebeye gider olarak işlendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _cart.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }

    public class PurchaseCartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductBarcode { get; set; }
        public int Quantity { get; set; }
        public decimal TotalCost { get; set; }
    }
