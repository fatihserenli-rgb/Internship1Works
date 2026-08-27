using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFA_CodeFirst.Models.Entity;

namespace WFA_CodeFirst.Models.Mapping
{
    public class PhotoCommentConfiguration : EntityTypeConfiguration<PhotoComment>
    {
        public PhotoCommentConfiguration() {

            Property(x => x.CommentID)
                .IsRequired();

            Property(x => x.ProfileID)
                .IsRequired();

            Property(x => x.PhotoId)
                .IsRequired();

            Property(x => x.Comment)
                .IsRequired()
                .HasMaxLength(1000);

            Property(x => x.CommentDate)
                .IsRequired()
                .HasColumnAnnotation("SqlDefaultValue", "GETDATE()");


        }
    }
}
