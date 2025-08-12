using MediatR;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.With_CQRS.Handlers
{
    internal class CreateProductCommandHadler : IRequestHandler<CreateProductCommand, int>
    {
        public CreateProductCommandHadler()
        {
            using(SqlConnection connection = new SqlConnection("write DB conn strimg"))
            {
                try
                {
                    connection.Open();
                    Console.WriteLine("Connection opened successfully!");

                }
                catch (SqlException ex)
                {

                }
            }
        }

        public Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult( 123456789);
        }
    }
}
