using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst.ORM.Entity
{
    public class Product
    {
       
        public int ID { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public short UnitInStock { get; set; }

        //Bir ürünün bir kategorisi olur --Mapping
        public int CategoryId { get; set; }
        public Category Category { get; set; } // Bir ürünün bir kategorisi olur o yüzden ütün içerisinde Category tipinde Categori tanımladık üst satırdada foreign key adını vermiş olduk. Bunun için isim Category ile başlaması gerekir. Algılaması için

        public Supplier Supplier { get; set; }
        public int SupplierId { get; set; }

    }
}
