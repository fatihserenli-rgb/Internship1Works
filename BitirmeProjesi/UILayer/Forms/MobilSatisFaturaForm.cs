using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Teknoroma.Business.Concrete;

namespace UILayer.Forms
{
    public partial class MobilSatisFaturaForm : Form
    {
        public MobilSatisFaturaForm()
        {
            InitializeComponent();
        }

        private SaleManager _saleService = new SaleManager();
        private ProductManager _productService = new ProductManager();
        private CustomerManager _customerService = new CustomerManager();
        private Repository<SaleDetail> _saleDetailRepository = new Repository<SaleDetail>();

        private int _selectedSaleId = 0;
        private void MobilSatisFaturaForm_Load(object sender, EventArgs e)
        {
            lblTotalAmount.Text = "0.00 YTL";
            LoadPendingOrders();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (cmbKasa.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen ödemeyi almadan ve faturayı kesmeden önce bulunduğunuz kasayı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_selectedSaleId == 0)
            {
                MessageBox.Show("Lütfen onaylamak için listeden bir sipariş seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Ödeme müşteriden tahsil edildi mi? Onaylıyor musunuz?", "Ödeme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _saleService.ApproveMobileSale(_selectedSaleId);

                    MessageBox.Show("Ödeme başarıyla tahsil edildi ve Fatura kesildi!\nSipariş ürünlerin hazırlanması için Depo'ya yönlendirildi.", "Satış Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadPendingOrders();
                }
                catch (Exception ex)
                {
                    string errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show(errorMessage, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingOrders();
        }

        private void LoadPendingOrders()
        {
            var pendingSales = _saleService.GetPendingMobileSales().Select(s => new
            {
                Id = s.Id,
                Musteri = _customerService.GetCustomerByIdentityNumber(s.Customer.IdentityNumber)?.FirstName + " " + s.Customer.LastName,
                Tarih = s.SaleDate.ToString("HH:mm:ss"),
                PersonelId = s.UserId
            }).ToList();

            dgvPendingOrders.DataSource = pendingSales;

            _selectedSaleId = 0;
            dgvOrderDetails.DataSource = null;
            lblTotalAmount.Text = "0.00 YTL";
        }

        private void dgvPendingOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedSaleId = Convert.ToInt32(dgvPendingOrders.Rows[e.RowIndex].Cells["Id"].Value);

                var details = _saleDetailRepository.GetAll(x => x.SaleId == _selectedSaleId).Select(d => new
                {
                    Barkod = _productService.GetProductById(d.ProductId).Barcode,
                    UrunAd = _productService.GetProductById(d.ProductId).ProductName,
                    Adet = d.Quantity,
                    BirimFiyat = d.UnitPrice,
                    Toplam = d.Quantity * d.UnitPrice
                }).ToList();

                dgvOrderDetails.DataSource = details;

                decimal totalAmount = details.Sum(x => x.Toplam);
                lblTotalAmount.Text = $"{totalAmount:N2} YTL";
            }
        }


    }
}
