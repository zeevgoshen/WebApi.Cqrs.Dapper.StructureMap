using System.Threading.Tasks;
using Dapper;
using WebApi.Cqrs.Dapper.StructureMap.Models;
using System.Data;

namespace WebApi.Cqrs.Dapper.StructureMap.Data
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly DbConnectionFactory _factory;
        public CustomerRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<int> CreateAsync(Customer c)
        {
            using (var conn = _factory.Create())
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@FirstName", c.FirstName);
                parameters.Add("@LastName", c.LastName);
                parameters.Add("@Email", c.Email);

                var id = await conn.QuerySingleAsync<int>("sp_CreateCustomer", parameters, commandType: CommandType.StoredProcedure);
                return id;
            }
        }

        public async Task<Customer> GetByIdAsync(int id)
        {
            using (var conn = _factory.Create())
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                return await conn.QuerySingleOrDefaultAsync<Customer>("sp_GetCustomerById", new { Id = id }, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
