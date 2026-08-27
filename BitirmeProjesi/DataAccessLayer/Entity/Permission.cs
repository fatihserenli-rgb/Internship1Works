using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entity
{
    public class Permission : BaseEntity
    {
        public string PermissionName { get; set; }

        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}
