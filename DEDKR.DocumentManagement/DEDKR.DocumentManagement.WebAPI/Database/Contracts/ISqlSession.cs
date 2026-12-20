using Microsoft.Data.SqlClient;

namespace DEDKR.DocumentManagement.WebAPI.Database.Contracts
{
    public interface ISqlSession
    {
        SqlConnection Connection { get; }

        SqlTransaction Transaction { get; }
    }
}
