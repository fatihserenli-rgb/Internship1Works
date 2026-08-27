using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WFA_CodeFirst.Models.Entity
{
    public class Photo
    {
        public int PhotoId { get; set; }
        public DateTime ShareDate { get; set; }

        public List<PhotoComment> photoComments { get; set; }
    }
}
