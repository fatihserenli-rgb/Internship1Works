using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst.ORM.Entity
{
    public class Category
    {
        
        public int ID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }

        //Bir kategorinin birden fazla ürünü olur
        //Mapping
        public List<Product> Products { get; set; } //bir kategorinin birden fazla ürünü olduğu için List tipi kullandık

    }
}
