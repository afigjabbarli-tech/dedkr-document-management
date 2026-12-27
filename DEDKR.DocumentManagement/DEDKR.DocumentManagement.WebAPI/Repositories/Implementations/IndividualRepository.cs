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

        public IndividualRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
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
