using System.Data;
using System.Data.SqlClient;

namespace WebApi.Cqrs.Dapper.StructureMap.Data
{
    public class DbConnectionFactory
    {
        private readonly string _connectionString;
        public DbConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }
        public IDbConnection Create()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
