using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFA_CodeFirst.Models.Entity;

namespace WFA_CodeFirst.Models.Mapping
{
    public class UserProfileConfiguration : EntityTypeConfiguration<UserProfile>
    {
        public UserProfileConfiguration()
        {
            Property(x => x.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            Property(x => x.LastName)
                .HasMaxLength(50)
                .IsRequired();

            Property(x => x.Email)
                .HasMaxLength(50);

            Property(x => x.UserId)
                .IsRequired();

            Property(x => x.Gender)
                .HasMaxLength(50);

            Property(x => x.ProfileID)
                .IsRequired();

        }
    }
}
