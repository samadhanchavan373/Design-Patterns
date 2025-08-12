using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.With_CQRS
{
    internal class ProductQuery : IRequest<ProductQuery>
    {
        public int Id { get; set; }

        public int Price { get; set; }

        public string Descriptions { get; set; }

        public int UnitSold { get; set; } 

        public Seller Seller { get; set; }

        public int Rating { get; set; }

        public string Category { get; set; }
    }
}
