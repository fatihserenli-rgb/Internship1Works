using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Teknoroma.Business.Concrete
{
    public class SupplierManager
    {
        private readonly Repository<Supplier> supplierRepository = new Repository<Supplier>();
        private readonly Repository<SupplierTransaction> transactionRepository = new Repository<SupplierTransaction>();
        private readonly ProductManager productService = new ProductManager();

        public SupplierManager() { }

        public void AddSupplier(Supplier supplier)
        {
            supplierRepository.Add(supplier);
        }

        public List<Supplier> GetAllSuppliers()
        {
            return supplierRepository.GetAll(x => x.IsActive).ToList();
        }

        public void AddSupplierTransaction(SupplierTransaction transaction)
        {
            var product = productService.GetProductById(transaction.ProductId);

            if (product == null)
            {
                throw new Exception($"Hata: {transaction.ProductId} ID'li ürün veritabanında bulunamadı!");
            }

            product.UnitsInStock += transaction.Quantity;
            productService.UpdateProduct(product);

            transactionRepository.Add(transaction);
        }
        public List<SupplierTransaction> GetTransactionsByFilter(DateTime startDate, DateTime endDate, int supplierId)
        {
            if (supplierId == 0)
            {
                return transactionRepository.GetAll(x => x.TransactionDate >= startDate && x.TransactionDate <= endDate).ToList();
            }
            else
            {
                return transactionRepository.GetAll(x => x.TransactionDate >= startDate && x.TransactionDate <= endDate && x.SupplierId == supplierId).ToList();
            }
        }

        public Supplier GetSupplierById(int id)
        {
            return supplierRepository.Get(x => x.Id == id);
        }

        public void UpdateSupplier(Supplier supplier)
        {
            supplierRepository.Update(supplier);
        }

        public void DeleteSupplier(Supplier supplier)
        {
            supplierRepository.Delete(supplier);
        }

        public bool HasTransactions(int supplierId)
        {
            return transactionRepository.GetAll(x => x.SupplierId == supplierId).Any();
        }

    }
}