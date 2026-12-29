using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class IndividualRepository : IIndividualRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;
        private readonly ISqlSession _sqlSession;

        public IndividualRepository(
            ISqlConnectionFactory sqlConnectionFactory,
            ISqlSession sqlSession)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
            _sqlSession = sqlSession;
        }

        // Fiziki şəxsin məlumatlarını bazaya əlavə edir.
        public async Task<long> AddIndividualAsync(
            Individual individual,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(individual);

            const string query = """
                INSERT INTO [dbo].[TBL_INDIVIDUALS]
                (
                    PERSON_ID,
                    PERSON_TYPE_ID,
                    FIRST_NAME,
                    LAST_NAME,
                    PATRONYMIC,
                    BIRTH_DATE,
                    FIN,
                    IDENTITY_CARD_TYPE_ID,
                    IDENTITY_CARD_SERIES_AND_NUMBER,
                    ADDRESS
                )
                OUTPUT INSERTED.PERSON_ID
                VALUES
                (
                    @PERSON_ID,
                    @PERSON_TYPE_ID,
                    @FIRST_NAME,
                    @LAST_NAME,
                    @PATRONYMIC,
                    @BIRTH_DATE,
                    @FIN,
                    @IDENTITY_CARD_TYPE_ID,
                    @IDENTITY_CARD_SERIES_AND_NUMBER,
                    @ADDRESS
                );
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@PERSON_ID", SqlDbType.BigInt).Value =
                    individual.PersonId;

            command.Parameters.Add(
                "@PERSON_TYPE_ID", SqlDbType.BigInt).Value =
                    individual.PersonTypeId;

            command.Parameters.Add(
                "@FIRST_NAME", SqlDbType.NVarChar, -1).Value =
                    (object?)individual.FirstName ?? DBNull.Value;

            command.Parameters.Add(
                "@LAST_NAME", SqlDbType.NVarChar, -1).Value =
                    (object?)individual.LastName ?? DBNull.Value;

            command.Parameters.Add(
                "@PATRONYMIC", SqlDbType.NVarChar, -1).Value =
                    (object?)individual.Patronymic ?? DBNull.Value;

            command.Parameters.Add(
                "@BIRTH_DATE", SqlDbType.Date).Value =
                    (object?)individual.BirthDate ?? DBNull.Value;

            command.Parameters.Add(
                "@FIN", SqlDbType.NVarChar, -1).Value =
                    (object?)individual.Fin ?? DBNull.Value;

            command.Parameters.Add(
                "@IDENTITY_CARD_TYPE_ID", SqlDbType.BigInt).Value =
                    individual.IdentityCardTypeId;

            command.Parameters.Add(
                "@IDENTITY_CARD_SERIES_AND_NUMBER",
                SqlDbType.NVarChar, -1).Value =
                    (object?)individual.IdentityCardSeriesAndNumber
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@ADDRESS", SqlDbType.NVarChar, -1).Value =
                    (object?)individual.Address ?? DBNull.Value;

            var result = await command.ExecuteScalarAsync(
                cancellationToken);

            if (result is not long personId)
            {
                throw new InvalidOperationException(
                    "Fiziki şəxsin identifikatorunu əldə etmək mümkün olmadı.");
            }

            return personId;
        }

        // FİN kodu əsasında fiziki şəxsin məlumatlarını əldə edir.
        public async Task<Individual?> GetIndividualByFinAsync(
            string fin,
            CancellationToken cancellationToken = default)
        {
            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_INDIVIDUAL_BY_FIN",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@FIN", SqlDbType.NVarChar, -1)
                .Value = fin;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
                return null;

            var identityCardTypeId = reader.GetInt64(
                reader.GetOrdinal("IDENTITY_CARD_TYPE_ID"));

            var individual = new Individual
            {
                PersonId = reader.GetInt64(
                    reader.GetOrdinal("PERSON_ID")),

                PersonTypeId = reader.GetInt64(
                    reader.GetOrdinal("PERSON_TYPE_ID")),

                FirstName = reader["FIRST_NAME"] as string,

                LastName = reader["LAST_NAME"] as string,

                Patronymic = reader["PATRONYMIC"] as string,

                BirthDate = reader["BIRTH_DATE"] as DateTime?,

                Fin = reader["FIN"] as string,

                IdentityCardTypeId = identityCardTypeId,

                IdentityCardSeriesAndNumber =
                    reader["IDENTITY_CARD_SERIES_AND_NUMBER"] as string,

                Address = reader["ADDRESS"] as string,

                IdentityCardType = new IdentityCardType
                {
                    IdentityCardTypeId = identityCardTypeId,

                    Name = reader.GetString(
                        reader.GetOrdinal("IDENTITY_CARD_TYPE_NAME"))
                }
            };

            if (await reader.ReadAsync(cancellationToken))
            {
                throw new InvalidOperationException(
                    "Eyni FİN koduna uyğun bir neçə fiziki şəxs tapıldı.");
            }

            return individual;
        }
    }
}
