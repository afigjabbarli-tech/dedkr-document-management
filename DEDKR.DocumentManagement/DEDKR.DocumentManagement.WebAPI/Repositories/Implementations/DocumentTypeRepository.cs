using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.AspNetCore.Connections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class DocumentTypeRepository : IDocumentTypeRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public DocumentTypeRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<List<MainDocumentTypeOptionDTO>> GetMainDocumentTypeOptionsAsync(
            string? search,
            CancellationToken cancellationToken = default)
        {
            var result = new List<MainDocumentTypeOptionDTO>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_MAIN_DOCUMENT_TYPE_OPTIONS",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@SEARCH", SqlDbType.NVarChar, -1)
                .Value = (object?)search ?? DBNull.Value;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new MainDocumentTypeOptionDTO
                {
                    value = reader.GetInt64(0),
                    label = reader.GetString(1)
                });
            }

            return result;
        }

        public async Task<List<SubDocumentTypeOptionDTO>> GetSubDocumentTypeOptionsAsync(
            long parentDocumentTypeId,
            string? search,
            CancellationToken cancellationToken = default)
        {
            var result = new List<SubDocumentTypeOptionDTO>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_SUB_DOCUMENT_TYPE_OPTIONS",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@PARENT_DOCUMENT_TYPE_ID", SqlDbType.BigInt)
                .Value = parentDocumentTypeId;

            command.Parameters.Add("@SEARCH", SqlDbType.NVarChar, -1)
                .Value = (object?)search ?? DBNull.Value;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new SubDocumentTypeOptionDTO
                {
                    value = reader.GetInt64(0),
                    label = reader.GetString(1)
                });
            }

            return result;
        }

        public async Task<DocumentDateRule?> GetDocumentDateRuleAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default)
        {
            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_DOCUMENT_DATE_RULE",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@DOCUMENT_TYPE_ID", SqlDbType.BigInt)
                .Value = documentTypeId;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new DocumentDateRule
            {
                DocumentDateRuleId = reader.GetInt64(
                    reader.GetOrdinal("DOCUMENT_DATE_RULE_ID")),

                DocumentTypeId = reader.GetInt64(
                    reader.GetOrdinal("DOCUMENT_TYPE_ID")),

                IsRequired = reader.GetBoolean(
                    reader.GetOrdinal("IS_REQUIRED"))
            };
        }

        public async Task<DocumentNumberRule?> GetDocumentNumberRuleAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default)
        {
            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_DOCUMENT_NUMBER_RULE",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@DOCUMENT_TYPE_ID", SqlDbType.BigInt)
                .Value = documentTypeId;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
                return null;

            var numberLabelOrdinal = reader.GetOrdinal("NUMBER_LABEL");
            var exactLengthOrdinal = reader.GetOrdinal("EXACT_LENGTH");

            return new DocumentNumberRule
            {
                DocumentNumberRuleId = reader.GetInt64(
                    reader.GetOrdinal("DOCUMENT_NUMBER_RULE_ID")),

                DocumentTypeId = reader.GetInt64(
                    reader.GetOrdinal("DOCUMENT_TYPE_ID")),

                NumberLabel = reader.IsDBNull(numberLabelOrdinal)
                    ? null
                    : reader.GetString(numberLabelOrdinal),

                IsRequired = reader.GetBoolean(
                    reader.GetOrdinal("IS_REQUIRED")),

                ExactLength = reader.IsDBNull(exactLengthOrdinal)
                    ? null
                    : reader.GetInt32(exactLengthOrdinal)
            };
        }

        // Seçilmiş sənəd növünə uyğun əmlak növlərini əldə edir.
        public async Task<List<PropertyType>> GetPropertyTypeOptionsAsync(
            long documentTypeId,
            string? search,
            CancellationToken cancellationToken = default)
        {
            var result = new List<PropertyType>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_PROPERTY_TYPE_OPTIONS_BY_DOCUMENT_TYPE",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@DOCUMENT_TYPE_ID", SqlDbType.BigInt)
                .Value = documentTypeId;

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

        public async Task<List<MainDocumentTypeOptionDTO>>
            GetMainDocumentTypesWithPropertyTypesAsync(
                string? search = null,
                CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    DOCUMENT_TYPE_ID,
                    NAME,
                    CHILD_DOCUMENT_TYPE_COUNT,
                    PROPERTY_TYPES
                FROM [dbo].[UFN_GET_MAIN_DOCUMENT_TYPES](@SEARCH)
                ORDER BY DOCUMENT_TYPE_ID;
                """;

            var documentTypes = new List<MainDocumentTypeOptionDTO>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                new SqlParameter("@SEARCH", SqlDbType.NVarChar, 500)
                {
                    Value = string.IsNullOrWhiteSpace(search)
                        ? DBNull.Value
                        : search.Trim()
                });

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            int documentTypeIdOrdinal =
                reader.GetOrdinal("DOCUMENT_TYPE_ID");

            int nameOrdinal =
                reader.GetOrdinal("NAME");

            int childCountOrdinal =
                reader.GetOrdinal("CHILD_DOCUMENT_TYPE_COUNT");

            int propertyTypesOrdinal =
                reader.GetOrdinal("PROPERTY_TYPES");

            while (await reader.ReadAsync(cancellationToken))
            {
                var propertyTypes = new List<PropertyTypeOptionDTO>();

                if (!reader.IsDBNull(propertyTypesOrdinal))
                {
                    string json =
                        reader.GetString(propertyTypesOrdinal);

                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        using var jsonDocument =
                            JsonDocument.Parse(json);

                        foreach (var item in
                            jsonDocument.RootElement.EnumerateArray())
                        {
                            propertyTypes.Add(new PropertyTypeOptionDTO
                            {
                                value = item
                                    .GetProperty("value")
                                    .GetInt64(),

                                label = item
                                    .GetProperty("name")
                                    .GetString()!
                            });
                        }
                    }
                }

                documentTypes.Add(new MainDocumentTypeOptionDTO
                {
                    value = reader.GetInt64(documentTypeIdOrdinal),

                    label = reader.IsDBNull(nameOrdinal)
                        ? null
                        : reader.GetString(nameOrdinal),

                    child_document_type_count = 
                        reader.IsDBNull(childCountOrdinal)
                            ? null
                            : checked((int)reader.GetInt64(childCountOrdinal)),

                    property_types = propertyTypes
                });
            }

            return documentTypes;
        }

        public async Task<DocumentType?> GetChildDocumentTypeByIdAsync(
    long documentTypeId,
    CancellationToken cancellationToken = default)
        {
            const string query = """
        SELECT
            DOCUMENT_TYPE_ID,
            DOCUMENT_CATEGORY_ID,
            PARENT_DOCUMENT_TYPE_ID,
            NAME,
            DESCRIPTION
        FROM [dbo].[DIC_DOCUMENT_TYPES]
        WHERE DOCUMENT_TYPE_ID = @DOCUMENT_TYPE_ID
          AND DOCUMENT_CATEGORY_ID = @DOCUMENT_CATEGORY_ID
          AND PARENT_DOCUMENT_TYPE_ID IS NOT NULL;
        """;

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            command.Parameters.Add(
                new SqlParameter("@DOCUMENT_TYPE_ID", SqlDbType.BigInt)
                {
                    Value = documentTypeId
                });

            command.Parameters.Add(
                new SqlParameter("@DOCUMENT_CATEGORY_ID", SqlDbType.BigInt)
                {
                    Value = 2L
                });

            await using var reader =
                await command.ExecuteReaderAsync(
                    CommandBehavior.SingleRow,
                    cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            int documentTypeIdOrdinal =
                reader.GetOrdinal("DOCUMENT_TYPE_ID");

            int documentCategoryIdOrdinal =
                reader.GetOrdinal("DOCUMENT_CATEGORY_ID");

            int parentDocumentTypeIdOrdinal =
                reader.GetOrdinal("PARENT_DOCUMENT_TYPE_ID");

            int nameOrdinal =
                reader.GetOrdinal("NAME");

            int descriptionOrdinal =
                reader.GetOrdinal("DESCRIPTION");

            return new DocumentType
            {
                Id = reader.GetInt64(documentTypeIdOrdinal),

                DocumentCategoryId =
                    reader.GetInt64(documentCategoryIdOrdinal),

                ParentDocumentTypeId =
                    reader.GetInt64(parentDocumentTypeIdOrdinal),

                Name = reader.GetString(nameOrdinal),

                Description = reader.IsDBNull(descriptionOrdinal)
                    ? null
                    : reader.GetString(descriptionOrdinal)
            };
        }
    }
}