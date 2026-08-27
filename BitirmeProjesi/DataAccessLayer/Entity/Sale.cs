using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entity
{
    public class Sale : BaseEntity
    {
        public string SaleNumber { get; set; }
        public int UserId { get; set; }
        public int? CustomerId { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal ExchangeRateUSD { get; set; }
        public decimal ExchangeRateEUR { get; set; }
        public string Status { get; set; }
        public string RegisterNumber { get; set; }

        public virtual User User { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual ICollection<SaleDetail> SaleDetails { get; set; }
    }
}
