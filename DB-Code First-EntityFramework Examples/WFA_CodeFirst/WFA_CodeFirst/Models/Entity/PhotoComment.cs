using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WFA_CodeFirst.Models.Entity
{
    public class PhotoComment
    {
        [Key] public int CommentID { get; set; }
        public int PhotoId { get; set; }
        public int ProfileID { get; set; }
        public string Comment {  get; set; }
        public DateTime CommentDate {  get; set; }
        
        public UserProfile Profile { get; set; }
        public Photo photo { get; set; }

    }
}
