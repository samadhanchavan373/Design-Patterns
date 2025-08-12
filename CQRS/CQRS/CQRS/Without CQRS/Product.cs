using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Without_CQRS
{
    internal class Product
    {
        public  int Id { get; set; }

        public int Price { get; set; } 

        public string Descriptions { get; set; }

        public int UnitSold { get; set; }  // not required while adding 

        public Seller Seller { get; set; }
        
        public int Rating { get; set; } // not required while adding 

        public string Category { get; set; }
    }
}
