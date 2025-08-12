using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.With_CQRS.Models
{
    internal class DeleteProductCommand : IRequest<HttpStatusCode>
    {
        public int Id { get; set; }
    }
}
