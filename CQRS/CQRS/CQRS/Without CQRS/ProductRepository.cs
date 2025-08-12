using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Without_CQRS
{
    internal class ProductRepository
    {
        public ProductRepository()
        {
            using (SqlConnection connection = new SqlConnection("connectionString"))
            {
                try
                {
                    connection.Open();
                }
                catch (SqlException ex)
                {
                    
                }

            }
        }
        public void Add(Product product) { }    

        public void Update(Product product) { } 

        public void Delete(Product product) { }

        public void Read(Product product) { }
    }
}
