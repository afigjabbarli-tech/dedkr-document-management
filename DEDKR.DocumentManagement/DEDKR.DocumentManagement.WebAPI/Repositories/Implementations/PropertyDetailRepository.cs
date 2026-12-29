using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;
using static System.Collections.Specialized.BitVector32;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class PropertyDetailRepository : IPropertyDetailRepository
    {
        private readonly ISqlSession _sqlSession;

        public PropertyDetailRepository(ISqlSession sqlSession)
        {
            _sqlSession = sqlSession;
        }

        public async Task<long> AddPropertyInformationAsync(
            PropertyInformation propertyInformation,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(propertyInformation);

            const string query = """
                INSERT INTO [dbo].[TBL_PROPERTY_INFORMATION]
                (
                    PROPERTY_NUMBER,
                    DOCUMENT_ID,
                    PROPERTY_TYPE_ID,
                    TERRITORIAL_UNIT_ID,
                    STREET_ID
                )
                VALUES
                (
                    @PROPERTY_NUMBER,
                    @DOCUMENT_ID,
                    @PROPERTY_TYPE_ID,
                    @TERRITORIAL_UNIT_ID,
                    @STREET_ID
                );

                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@PROPERTY_NUMBER",
                SqlDbType.NVarChar, -1).Value =
                    propertyInformation.PropertyNumber;

            command.Parameters.Add(
                "@DOCUMENT_ID",
                SqlDbType.BigInt).Value =
                    propertyInformation.DocumentId;

            command.Parameters.Add(
                "@PROPERTY_TYPE_ID",
                SqlDbType.BigInt).Value =
                    propertyInformation.PropertyTypeId;

            command.Parameters.Add(
                "@TERRITORIAL_UNIT_ID",
                SqlDbType.BigInt).Value =
                    (object?)propertyInformation.TerritorialUnitId
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@STREET_ID",
                SqlDbType.BigInt).Value =
                    (object?)propertyInformation.StreetId
                    ?? DBNull.Value;

            var result = await command.ExecuteScalarAsync(
                cancellationToken);

            if (result is not long propertyInformationId)
            {
                throw new InvalidOperationException(
                    "Əmlak məlumatlarının identifikatorunu əldə etmək mümkün olmadı.");
            }

            return propertyInformationId;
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
