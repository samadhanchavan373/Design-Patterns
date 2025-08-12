using CQRS.With_CQRS.Models;
using MediatR;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.With_CQRS.Handlers
{
    internal class DeleteProductCommandHadler : IRequestHandler<DeleteProductCommand, HttpStatusCode>
    {
        public DeleteProductCommandHadler()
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

        public Task<HttpStatusCode> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult( HttpStatusCode.OK);
        }
    }
}
