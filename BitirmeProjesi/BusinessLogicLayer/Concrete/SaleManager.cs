using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Teknoroma.Business.Concrete
{
    public class SaleManager
    {
        private readonly Repository<Sale> _saleRepository = new Repository<Sale>();
        private readonly ProductManager productManager = new ProductManager();

        public SaleManager() { }

        public void CreateSale(Sale sale)
        {
            if (string.IsNullOrEmpty(sale.SaleNumber))
            {
                sale.SaleNumber = $"SL-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 5).ToUpper()}";
            }

            foreach (var detail in sale.SaleDetails)
            {
                var product = productManager.GetProductById(detail.ProductId);
                if (product.UnitsInStock < detail.Quantity)
                {
                    throw new Exception($"Stok yetersiz! {product.ProductName} ürününden stokta sadece {product.UnitsInStock} adet var.");
                }

                product.UnitsInStock -= detail.Quantity;

                productManager.UpdateProduct(product);
            }

            _saleRepository.Add(sale);
        }

        public List<Sale> GetPendingSales()
        {
            return _saleRepository.GetAll(x => x.Status == "Depodan Bekleniyor").OrderBy(x => x.SaleDate).ToList();
        }

        public void MarkAsDelivered(int saleId)
        {
            var sale = _saleRepository.Get(x => x.Id == saleId);
            if (sale != null)
            {
                sale.Status = "Tamamlandı";
                _saleRepository.Update(sale);
            }
        }
        public List<Sale> GetPendingMobileSales()
        {
            return _saleRepository.GetAll(filter:x => x.Status == "Kasada Onay Bekliyor",include:x => x.Include(x => x.Customer)).OrderBy(x => x.SaleDate).ToList();
        }

        public void ApproveMobileSale(int saleId)
        {
            var sale = _saleRepository.Get(x => x.Id == saleId);
            if (sale != null)
            {
                sale.Status = "Depodan Bekleniyor";
                _saleRepository.Update(sale);
            }
            else
            {
                throw new Exception("Onaylanacak sipariş bulunamadı!");
            }
        }

        public List<Sale> GetCompletedSalesForReport(DateTime startDate, DateTime endDate)
        {
            return _saleRepository.GetAll(x =>
                x.SaleDate >= startDate &&
                x.SaleDate <= endDate &&
                (x.Status == "Depodan Bekleniyor" || x.Status == "Tamamlandı")
            ).ToList();
        }
    }
}