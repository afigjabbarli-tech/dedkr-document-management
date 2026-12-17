using Microsoft.Data.SqlClient;

namespace DEDKR.DocumentManagement.WebAPI.Database.Contracts
{
    public interface ISqlConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
