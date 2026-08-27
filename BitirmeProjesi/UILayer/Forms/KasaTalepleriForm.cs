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
    public partial class KasaTalepleriForm : Form
    {
        public KasaTalepleriForm()
        {
            InitializeComponent();
        }

        private SaleManager _saleService = new SaleManager();
        private ProductManager _productService = new ProductManager();
        private Repository<SaleDetail> _saleDetailRepository = new Repository<SaleDetail>();

        private int _selectedSaleId = 0;
        private void KasaTalepleriForm_Load(object sender, EventArgs e)
        {
            LoadPendingOrders();
        }
        
        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingOrders();
        }

        private void LoadPendingOrders()
        {
            var pendingSales = _saleService.GetPendingSales().Select(s => new
            {
                Id = s.Id,
                Kasa = s.RegisterNumber,
                Tarih = s.SaleDate.ToString("HH:mm:ss")
            }).ToList();

            dgvOrders.DataSource = pendingSales;

            _selectedSaleId = 0;
            dgvOrderDetails.DataSource = null;
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedSaleId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["Id"].Value);

                var details = _saleDetailRepository.GetAll(x => x.SaleId == _selectedSaleId).Select(d => new
                {
                    UrunAd = _productService.GetProductById(d.ProductId).ProductName,
                    Barkod = _productService.GetProductById(d.ProductId).Barcode,
                    Adet = d.Quantity
                }).ToList();

                dgvOrderDetails.DataSource = details;
            }
        }

        private void btnDeliver_Click(object sender, EventArgs e)
        {
            if (_selectedSaleId == 0)
            {
                MessageBox.Show("Lütfen teslim edilecek bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _saleService.MarkAsDelivered(_selectedSaleId);

                MessageBox.Show("Sipariş başarıyla kasaya teslim edildi!", "Teslimat Onayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPendingOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
