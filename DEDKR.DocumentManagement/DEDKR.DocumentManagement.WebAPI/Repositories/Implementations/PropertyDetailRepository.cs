using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class PropertyDetailRepository : IPropertyDetailRepository
    {
        private readonly ISqlSession _sqlSession;

        public PropertyDetailRepository(ISqlSession sqlSession)
        {
            _sqlSession = sqlSession;
        }

        public async Task<long> AddPropertyDetailAsync(
            PropertyDetail propertyDetail,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                INSERT INTO dbo.TBL_PROPERTY_DETAILS
                (
                    DOCUMENT_ID,
                    PROPERTY_TYPE_ID,
                    TERRITORIAL_UNIT_ID,
                    STREET_OR_AVENUE,
                    PROPERTY_NUMBER
                )
                VALUES
                (
                    @DocumentId,
                    @PropertyTypeId,
                    @TerritorialUnitId,
                    @StreetOrAvenue,
                    @PropertyNumber
                );

                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;

            command.Parameters.Add(
                "@DocumentId",
                SqlDbType.BigInt).Value =
                    propertyDetail.DocumentId;

            command.Parameters.Add(
                "@PropertyTypeId",
                SqlDbType.BigInt).Value =
                    propertyDetail.PropertyTypeId;

            command.Parameters.Add(
                "@TerritorialUnitId",
                SqlDbType.BigInt).Value =
                    propertyDetail.TerritorialUnitId;

            command.Parameters.Add(
                "@StreetOrAvenue",
                SqlDbType.NVarChar, -1).Value =
                    (object?)propertyDetail.StreetOrAvenue
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@PropertyNumber",
                SqlDbType.NVarChar, -1).Value =
                    (object?)propertyDetail.PropertyNumber
                    ?? DBNull.Value;

            var result = await command
                .ExecuteScalarAsync(cancellationToken);

            return result is long id
                ? id
                : throw new InvalidOperationException(
                    "Əmlak məlumatlarının ID-si alınmadı.");
        }
    }
}
