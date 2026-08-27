using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Teknoroma.Business.Concrete
{
    public class ProductManager
    {
        private readonly Repository<Product> productRepository = new Repository<Product>();

        public ProductManager() { }

        public Product GetProductByBarcode(string barcode)
        {
            var product = productRepository.Get(x => x.Barcode == barcode && x.IsActive);
            if (product == null)
            {
                throw new Exception("Bu barkoda ait aktif bir ürün bulunamadı!");
            }
            return product;
        }

        public List<Product> GetAllProducts()
        {
            return productRepository.GetAll(filter : x => x.IsActive, include: query => query.Include(x => x.supplier)).ToList();
        }

        public List<Product> GetCriticalStockProducts()
        {
            return productRepository.GetAll(x => x.IsActive && x.UnitsInStock <= x.CriticalStockLevel).ToList();
        }

        public void AddProduct(Product product)
        {
            var existingProduct = productRepository.Get(x => x.Barcode == product.Barcode);
            if (existingProduct != null)
            {
                throw new Exception("Bu barkod ile sisteme zaten bir ürün kayıtlı!");
            }

            productRepository.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            productRepository.Update(product);
        }

        public List<Product> ProductReport()
        {
            return productRepository.GetAll(include: query => query.Include(x => x.category)).ToList();
        }
        public List<Product> GetInActiveProducts()
        {
            return productRepository.GetAll(filter: x => !x.IsActive, include: x => x.Include(x => x.category)).ToList();
        }

        public Product GetProductById(int id)
        {
            return productRepository.Get(x => x.Id == id);
        }
    }
}