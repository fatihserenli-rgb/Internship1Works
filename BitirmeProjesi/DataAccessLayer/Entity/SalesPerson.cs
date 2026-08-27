using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entity
{
    public class SalesPerson : BaseEntity
    {
        public int UserId { get; set; }
        public decimal SalesQuota { get; set; }
        public decimal CommissionRate { get; set; }

        public virtual User User { get; set; }
    }
}
