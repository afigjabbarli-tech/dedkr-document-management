using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.AspNetCore.Connections;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class PropertyTypeRepository : IPropertyTypeRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public PropertyTypeRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        // Əmlak növlərini axtarış imkanı ilə bazadan əldə edir.
        public async Task<List<PropertyType>> GetPropertyTypeOptionsAsync(
            string? search,
            CancellationToken cancellationToken = default)
        {
            var result = new List<PropertyType>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_PROPERTY_TYPE_OPTIONS",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@SEARCH", SqlDbType.NVarChar, -1)
                .Value = (object?)search ?? DBNull.Value;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            var idOrdinal = reader.GetOrdinal("ID");
            var nameOrdinal = reader.GetOrdinal("NAME");
            var descriptionOrdinal = reader.GetOrdinal("DESC");

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new PropertyType
                {
                    Id = reader.GetInt64(idOrdinal),

                    Name = reader.GetString(nameOrdinal),

                    Description = reader.IsDBNull(descriptionOrdinal)
                        ? null
                        : reader.GetString(descriptionOrdinal)
                });
            }

            return result;
        }

        // Seçilmiş əmlak növünə uyğun texniki xana qaydalarını əldə edir.
        public async Task<List<PropertyTypeFieldRule>> GetPropertyTypeFieldRulesAsync(
            long propertyTypeId,
            CancellationToken cancellationToken = default)
        {
            var result = new List<PropertyTypeFieldRule>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_PROPERTY_TYPE_FIELD_RULES",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PROPERTY_TYPE_ID", SqlDbType.BigInt)
                .Value = propertyTypeId;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            var fieldKeyOrdinal = reader.GetOrdinal("FIELD_KEY");
            var labelOrdinal = reader.GetOrdinal("LABEL");
            var isVisibleOrdinal = reader.GetOrdinal("IS_VISIBLE");
            var isRequiredOrdinal = reader.GetOrdinal("IS_REQUIRED");
            var sortOrderOrdinal = reader.GetOrdinal("SORT_ORDER");

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new PropertyTypeFieldRule
                {
                    FieldKey = reader.GetString(fieldKeyOrdinal),

                    Label = reader.GetString(labelOrdinal),

                    IsVisible = reader.GetBoolean(isVisibleOrdinal),

                    IsRequired = reader.GetBoolean(isRequiredOrdinal),

                    SortOrder = reader.IsDBNull(sortOrderOrdinal)
                        ? null
                        : reader.GetInt32(sortOrderOrdinal)
                });
            }

            return result;
        }

        public async Task<List<PropertyTypeWithDocumentTypeCountDTO>>
            GetPropertyTypesWithDocumentTypeCountsAsync(
                CancellationToken cancellationToken = default)
        {
            const string procedureName =
                "dbo.USP_GET_PROPERTY_TYPES_WITH_DOCUMENT_TYPE_COUNTS";

            var propertyTypes =
                new List<PropertyTypeWithDocumentTypeCountDTO>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = procedureName;
            command.CommandType = CommandType.StoredProcedure;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            int valueOrdinal =
                reader.GetOrdinal("VALUE");

            int nameOrdinal =
                reader.GetOrdinal("NAME");

            int documentTypeCountOrdinal =
                reader.GetOrdinal("DOCUMENT_TYPE_COUNT");

            while (await reader.ReadAsync(cancellationToken))
            {
                propertyTypes.Add(
                    new PropertyTypeWithDocumentTypeCountDTO
                    {
                        value =
                            reader.GetInt64(valueOrdinal),

                        name =
                            reader.GetString(nameOrdinal),

                        document_type_count =
                            reader.GetInt64(documentTypeCountOrdinal)
                    });
            }

            return propertyTypes;
        }
    }
}