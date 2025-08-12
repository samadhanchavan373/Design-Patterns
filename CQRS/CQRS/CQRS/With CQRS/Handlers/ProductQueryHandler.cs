using MediatR;
using Microsoft.Azure.Cosmos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.With_CQRS.Handlers
{
    public class ProductQueryHandler : IRequestHandler<ProductQuery, ProductQuery>
    {
        public ProductQueryHandler()
        {
            CosmosClient cosmosClient = new CosmosClient("connstring");
        }

        Task<ProductQuery> IRequestHandler<ProductQuery, ProductQuery>.Handle(ProductQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new ProductQuery());
        }
    }
}
