using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class PropertyTechnicalDetailRepository
        : IPropertyTechnicalDetailRepository
    {
        private readonly ISqlSession _sqlSession;

        public PropertyTechnicalDetailRepository(
            ISqlSession sqlSession)
        {
            _sqlSession = sqlSession;
        }

        public async Task AddPropertyTechnicalDetailAsync(
            PropertyTechnicalDetail propertyTechnicalDetail,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(propertyTechnicalDetail);

            const string query = """
                INSERT INTO dbo.TBL_PROPERTY_TECHNICAL_DETAILS
                (
                    PROPERTY_INFORMATION_ID,
                    TOTAL_AREA,
                    LIVING_AREA,
                    MAIN_AREA,
                    AUXILIARY_AREA,
                    ROOM_COUNT,
                    LAND_AREA,
                    PROPERTY_COUNT
                )
                VALUES
                (
                    @PropertyInformationId,
                    @TotalArea,
                    @LivingArea,
                    @MainArea,
                    @AuxiliaryArea,
                    @RoomCount,
                    @LandArea,
                    @PropertyCount
                );
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@PropertyInformationId",
                SqlDbType.BigInt).Value =
                    propertyTechnicalDetail.PropertyInformationId;

            command.Parameters.Add(
                "@TotalArea",
                SqlDbType.Decimal).Value =
                    (object?)propertyTechnicalDetail.TotalArea
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@LivingArea",
                SqlDbType.Decimal).Value =
                    (object?)propertyTechnicalDetail.LivingArea
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@MainArea",
                SqlDbType.Decimal).Value =
                    (object?)propertyTechnicalDetail.MainArea
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@AuxiliaryArea",
                SqlDbType.Decimal).Value =
                    (object?)propertyTechnicalDetail.AuxiliaryArea
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@RoomCount",
                SqlDbType.Int).Value =
                    (object?)propertyTechnicalDetail.RoomCount
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@LandArea",
                SqlDbType.Decimal).Value =
                    (object?)propertyTechnicalDetail.LandArea
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@PropertyCount",
                SqlDbType.Int).Value =
                    (object?)propertyTechnicalDetail.PropertyCount
                    ?? DBNull.Value;

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}