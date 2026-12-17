using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using Microsoft.Data.SqlClient;

namespace DEDKR.DocumentManagement.WebAPI.Database.Implementations
{
    public class SqlConnectionFactory : ISqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DocumentManagementConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string was not found.");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
