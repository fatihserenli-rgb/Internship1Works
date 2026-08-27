using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entity
{
    public class SupportTicket : BaseEntity
    {
        public int ReportedByUserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public bool IsAppIssue { get; set; }

        public virtual User ReportedByUser { get; set; }
    }
}
