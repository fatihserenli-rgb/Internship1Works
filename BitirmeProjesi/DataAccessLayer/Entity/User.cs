using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entity
{
    public class User : BaseEntity
    {
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public decimal Salary { get; set; }
        public virtual Role Role { get; set; }
        public virtual SalesPerson SalesPerson { get; set; }
    }
}
