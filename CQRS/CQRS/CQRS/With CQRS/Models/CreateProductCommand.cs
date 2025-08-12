using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.With_CQRS
{
    internal class CreateProductCommand : IRequest<int>
    {
        public string Descriptions { get; set; }

        public string Category { get; set; }
    }
}
