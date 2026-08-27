using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entity
{
    public class Expense : BaseEntity
    {
        public string ExpenseType { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public decimal ExchangeRateUSD { get; set; }
        public decimal ExchangeRateEUR { get; set; }
    }
}
