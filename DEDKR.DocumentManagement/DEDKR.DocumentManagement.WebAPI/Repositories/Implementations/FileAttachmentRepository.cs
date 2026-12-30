using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public sealed class FileAttachmentRepository(
        ISqlSession session) : IFileAttachmentRepository
    {
        public async Task<long> AddFileAttachmentAsync(
            FileAttachment fileAttachment,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(fileAttachment);

            const string query = """
                INSERT INTO [dbo].[TBL_FILE_ATTACHMENTS]
                (
                    DOCUMENT_ID,
                    FILE_METADATA_ID,
                    FILE_PURPOSE,
                    IS_PRIMARY,
                    SORT_ORDER
                )
                OUTPUT INSERTED.FILE_ATTACHMENT_ID
                VALUES
                (
                    @DOCUMENT_ID,
                    @FILE_METADATA_ID,
                    @FILE_PURPOSE,
                    @IS_PRIMARY,
                    @SORT_ORDER
                );
                """;

            await using var command =
                session.Connection.CreateCommand();

            command.Transaction = session.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@DOCUMENT_ID",
                SqlDbType.BigInt).Value =
                    fileAttachment.DocumentId;

            command.Parameters.Add(
                "@FILE_METADATA_ID",
                SqlDbType.BigInt).Value =
                    fileAttachment.FileMetadataId;

            command.Parameters.Add(
                "@FILE_PURPOSE",
                SqlDbType.Int).Value =
                    (int)fileAttachment.FilePurpose;

            command.Parameters.Add(
                "@IS_PRIMARY",
                SqlDbType.Bit).Value =
                    fileAttachment.IsPrimary;

            command.Parameters.Add(
                "@SORT_ORDER",
                SqlDbType.Int).Value =
                    fileAttachment.SortOrder;

            var result = await command.ExecuteScalarAsync(
                cancellationToken);

            if (result is not long fileAttachmentId ||
                fileAttachmentId <= 0)
            {
                throw new InvalidOperationException(
                    "Sənədlə fayl arasındakı əlaqənin identifikatorunu əldə etmək mümkün olmadı.");
            }

            return fileAttachmentId;
        }
    }
}