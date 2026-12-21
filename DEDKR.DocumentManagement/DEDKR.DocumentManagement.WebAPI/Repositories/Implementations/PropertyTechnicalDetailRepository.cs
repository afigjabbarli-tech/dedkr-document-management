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
            const string query = """
                INSERT INTO dbo.TBL_PROPERTY_TECHNICAL_DETAILS
                (
                    PROPERTY_DETAIL_ID,
                    TOTAL_AREA,
                    LIVING_AREA,
                    MAIN_AREA,
                    AUXILIARY_AREA,
                    ROOM_COUNT,
                    LAND_AREA,
                    FLOOR_NUMBER,
                    ENTRANCE
                )
                VALUES
                (
                    @PropertyDetailId,
                    @TotalArea,
                    @LivingArea,
                    @MainArea,
                    @AuxiliaryArea,
                    @RoomCount,
                    @LandArea,
                    @FloorNumber,
                    @Entrance
                );
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;

            command.Parameters.Add(
                "@PropertyDetailId",
                SqlDbType.BigInt).Value =
                    propertyTechnicalDetail.PropertyDetailId;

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
                "@FloorNumber",
                SqlDbType.Int).Value =
                    (object?)propertyTechnicalDetail.FloorNumber
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@Entrance",
                SqlDbType.NVarChar, -1).Value =
                    (object?)propertyTechnicalDetail.Entrance
                    ?? DBNull.Value;

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
