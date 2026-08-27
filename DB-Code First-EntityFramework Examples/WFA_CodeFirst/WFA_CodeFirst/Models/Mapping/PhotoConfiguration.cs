using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFA_CodeFirst.Models.Entity;

namespace WFA_CodeFirst.Models.Mapping
{
    public class PhotoConfiguration : EntityTypeConfiguration<Photo>
    {
        public PhotoConfiguration()
        {
            Property(x => x.PhotoId)
                .IsRequired();

            Property(x => x.ShareDate)
                .IsRequired()
                .HasColumnAnnotation("SqlDefaultValue", "GETDATE()");
        }
    }
}
