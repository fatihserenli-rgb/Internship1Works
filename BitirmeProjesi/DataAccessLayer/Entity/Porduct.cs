using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entity
{
    public class Product : BaseEntity
    {
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public int CriticalStockLevel { get; set; }

        public virtual Category category { get; set; }
        public virtual Supplier supplier { get; set; }
    }
}
