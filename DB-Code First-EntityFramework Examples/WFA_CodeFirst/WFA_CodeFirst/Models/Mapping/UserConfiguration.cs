using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFA_CodeFirst.Models.Entity;

namespace WFA_CodeFirst.Models.Mapping
{
    public class UserConfiguration : EntityTypeConfiguration<User>
    {
        public UserConfiguration() {
            Property(x => x.UserId)
                .IsRequired();

            Property(x => x.UserName)
                .IsRequired()
                .HasMaxLength(50);

            Property(x => x.Password)
                .IsRequired()
                .HasMaxLength(50);

            Property(x => x.Email)
                .HasMaxLength(50);

            Property(x => x.AccCreateDate)
                .IsRequired()
                .HasColumnAnnotation("SqlDefaultValue", "GETDATE()");
        }
    }
}


// NtierArchitecture nedir. 

// NtierArchitecture mimarisi ile bir proje tasarla. 
