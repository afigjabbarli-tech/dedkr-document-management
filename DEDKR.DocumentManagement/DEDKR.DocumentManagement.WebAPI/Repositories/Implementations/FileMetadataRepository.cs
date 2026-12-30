using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public sealed class FileMetadataRepository(
        ISqlSession session) : IFileMetadataRepository
    {
        public async Task<long> AddFileMetadataAsync(
            FileMetadata fileMetadata,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(fileMetadata);

            const string query = """
                INSERT INTO [dbo].[TBL_FILE_METADATA]
                (
                    ORIGINAL_FILE_NAME,
                    STORED_FILE_NAME,
                    STORAGE_KEY,
                    CONTENT_TYPE,
                    EXTENSION,
                    SIZE_BYTES,
                    CHECKSUM,
                    STORAGE_PROVIDER,
                    FILE_CATEGORY,
                    FILE_FORMAT
                )
                OUTPUT INSERTED.FILE_METADATA_ID
                VALUES
                (
                    @ORIGINAL_FILE_NAME,
                    @STORED_FILE_NAME,
                    @STORAGE_KEY,
                    @CONTENT_TYPE,
                    @EXTENSION,
                    @SIZE_BYTES,
                    @CHECKSUM,
                    @STORAGE_PROVIDER,
                    @FILE_CATEGORY,
                    @FILE_FORMAT
                );
                """;

            await using var command =
                session.Connection.CreateCommand();

            command.Transaction = session.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@ORIGINAL_FILE_NAME",
                SqlDbType.NVarChar, -1).Value =
                    fileMetadata.OriginalFileName;

            command.Parameters.Add(
                "@STORED_FILE_NAME",
                SqlDbType.NVarChar, -1).Value =
                    fileMetadata.StoredFileName;

            command.Parameters.Add(
                "@STORAGE_KEY",
                SqlDbType.NVarChar, -1).Value =
                    fileMetadata.StorageKey;

            command.Parameters.Add(
                "@CONTENT_TYPE",
                SqlDbType.NVarChar, -1).Value =
                    fileMetadata.ContentType;

            command.Parameters.Add(
                "@EXTENSION",
                SqlDbType.NVarChar, -1).Value =
                    fileMetadata.Extension;

            command.Parameters.Add(
                "@SIZE_BYTES",
                SqlDbType.BigInt).Value =
                    fileMetadata.SizeBytes;

            command.Parameters.Add(
                "@CHECKSUM",
                SqlDbType.NVarChar, -1).Value =
                    (object?)fileMetadata.Checksum ?? DBNull.Value;

            command.Parameters.Add(
                "@STORAGE_PROVIDER",
                SqlDbType.Int).Value =
                    (int)fileMetadata.StorageProvider;

            command.Parameters.Add(
                "@FILE_CATEGORY",
                SqlDbType.Int).Value =
                    (int)fileMetadata.FileCategory;

            command.Parameters.Add(
                "@FILE_FORMAT",
                SqlDbType.Int).Value =
                    (int)fileMetadata.FileFormat;

            var result = await command.ExecuteScalarAsync(
                cancellationToken);

            if (result is not long fileMetadataId ||
                fileMetadataId <= 0)
            {
                throw new InvalidOperationException(
                    "Faylın metadata məlumatlarının identifikatorunu əldə etmək mümkün olmadı.");
            }

            return fileMetadataId;
        }
    }
}