using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.AspNetCore.Connections;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class TerritorialUnitRepository
        : ITerritorialUnitRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public TerritorialUnitRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<TerritorialUnitOptionsResponseDTO?>
            GetTerritorialUnitOptionsAsync(
                long? parentId = null,
                CancellationToken cancellationToken = default)
        {
            const string query = """
                DECLARE @ResolvedParentId BIGINT = COALESCE
                (
                    @ParentId,
                    (
                        SELECT TERRITORIAL_UNIT_ID
                        FROM dbo.DIC_TERRITORIAL_UNITS
                        WHERE PARENT_TERRITORIAL_UNIT_ID IS NULL
                          AND TERRITORIAL_UNIT_TYPE_ID = 10
                    )
                );

                -- Parent territorial unit

                SELECT
                    TERRITORIAL_UNIT_ID,
                    NAME
                FROM dbo.DIC_TERRITORIAL_UNITS
                WHERE TERRITORIAL_UNIT_ID = @ResolvedParentId;


                -- Child territorial units

                SELECT
                    T.TERRITORIAL_UNIT_ID,
                    T.NAME,
                    T.TERRITORIAL_UNIT_TYPE_ID,
                    TT.NAME AS TYPE_NAME,

                    CAST(
                        CASE
                            WHEN EXISTS
                            (
                                SELECT 1
                                FROM dbo.DIC_TERRITORIAL_UNITS AS CHILD
                                WHERE CHILD.PARENT_TERRITORIAL_UNIT_ID =
                                      T.TERRITORIAL_UNIT_ID
                            )
                            THEN 1
                            ELSE 0
                        END AS BIT
                    ) AS HAS_CHILDREN

                FROM dbo.DIC_TERRITORIAL_UNITS AS T

                INNER JOIN dbo.DIC_TERRITORIAL_UNIT_TYPES AS TT
                    ON T.TERRITORIAL_UNIT_TYPE_ID =
                       TT.TERRITORIAL_UNIT_TYPE_ID

                WHERE T.PARENT_TERRITORIAL_UNIT_ID =
                      @ResolvedParentId

                ORDER BY
                    T.NAME,
                    T.TERRITORIAL_UNIT_ID;
                """;

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command =
                connection.CreateCommand();

            command.CommandText = query;

            var parentIdParameter = command.CreateParameter();

            parentIdParameter.ParameterName = "@ParentId";
            parentIdParameter.DbType = DbType.Int64;
            parentIdParameter.Value =
                (object?)parentId ?? DBNull.Value;

            command.Parameters.Add(parentIdParameter);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);


            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            var response = new TerritorialUnitOptionsResponseDTO
            {
                Parent = new TerritorialUnitParentDTO
                {
                    Id = reader.GetInt64(0),

                    Name = reader.IsDBNull(1)
                        ? null
                        : reader.GetString(1)
                }
            };


            if (await reader.NextResultAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    response.Options.Add(
                        new TerritorialUnitOptionDTO
                        {
                            Id = reader.GetInt64(0),

                            Name = reader.IsDBNull(1)
                                ? null
                                : reader.GetString(1),

                            TypeId = reader.GetInt64(2),

                            TypeName = reader.IsDBNull(3)
                                ? null
                                : reader.GetString(3),

                            HasChildren = reader.GetBoolean(4)
                        });
                }
            }

            return response;
        }

        public async Task<TerritorialUnit?> GetByIdAsync(
    long territorialUnitId,
    CancellationToken cancellationToken = default)
        {
            const string query = """
        SELECT
            TERRITORIAL_UNIT_ID,
            PARENT_TERRITORIAL_UNIT_ID,
            TERRITORIAL_UNIT_TYPE_ID,
            NAME
        FROM dbo.DIC_TERRITORIAL_UNITS
        WHERE TERRITORIAL_UNIT_ID = @TerritorialUnitId;
        """;

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            command.Parameters.Add(
                "@TerritorialUnitId",
                SqlDbType.BigInt).Value = territorialUnitId;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new TerritorialUnit
            {
                Id = reader.GetInt64(0),

                ParentTerritorialUnitId = reader.IsDBNull(1)
                    ? null
                    : reader.GetInt64(1),

                TerritorialUnitTypeId = reader.GetInt64(2),

                Name = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3)
            };
        }
    }
}
