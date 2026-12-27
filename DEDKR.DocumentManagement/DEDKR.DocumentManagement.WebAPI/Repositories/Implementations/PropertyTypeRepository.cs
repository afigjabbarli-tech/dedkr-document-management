//using dedkr.documentmanagement.webapi.database.contracts;
//using dedkr.documentmanagement.webapi.entities;
//using dedkr.documentmanagement.webapi.repositories.contracts;
//using system.data;

//namespace dedkr.documentmanagement.webapi.repositories.implementations
//{
//    public class propertytyperepository : ipropertytyperepository
//    {
//        private readonly isqlconnectionfactory _connectionfactory;

//        public propertytyperepository(
//            isqlconnectionfactory connectionfactory)
//        {
//            _connectionfactory = connectionfactory;
//        }

//        public async task<list<propertytype>> getoptionsasync(
//            string? search = null,
//            cancellationtoken cancellationtoken = default)
//        {
//            const string query = """
//                select
//                    property_type_id,
//                    name
//                from dbo.dic_property_types
//                where
//                (
//                    @search is null
//                    or name like n'%' + @search + n'%' escape n'~'
//                )
//                order by property_type_id;
//                """;

//            var propertytypes = new list<propertytype>();

//            await using var connection =
//                _connectionfactory.createconnection();

//            await connection.openasync(cancellationtoken);

//            await using var command = connection.createcommand();

//            command.commandtext = query;

//            search = string.isnullorwhitespace(search)
//                ? null
//                : search.trim();

//            if (search is not null)
//            {
//                search = search
//                    .replace("~", "~~")
//                    .replace("%", "~%")
//                    .replace("_", "~_")
//                    .replace("[", "~[");
//            }

//            command.parameters.add(
//                "@search",
//                sqldbtype.nvarchar,
//                500).value =
//                    (object?)search ?? dbnull.value;

//            await using var reader =
//                await command.executereaderasync(cancellationtoken);

//            while (await reader.readasync(cancellationtoken))
//            {
//                propertytypes.add(new propertytype
//                {
//                    id = reader.getint64(0),

//                    name = reader.isdbnull(1)
//                        ? null
//                        : reader.getstring(1)
//                });
//            }

//            return propertytypes;
//        }

//        public async task<propertytype?> getbyidasync(
//    long propertytypeid,
//    cancellationtoken cancellationtoken = default)
//        {
//            const string query = """
//        select
//            property_type_id,
//            name
//        from dbo.dic_property_types
//        where property_type_id = @propertytypeid;
//        """;

//            await using var connection =
//                _connectionfactory.createconnection();

//            await connection.openasync(cancellationtoken);

//            await using var command = connection.createcommand();

//            command.commandtext = query;

//            command.parameters.add(
//                "@propertytypeid",
//                sqldbtype.bigint).value = propertytypeid;

//            await using var reader =
//                await command.executereaderasync(cancellationtoken);

//            if (!await reader.readasync(cancellationtoken))
//            {
//                return null;
//            }

//            return new propertytype
//            {
//                id = reader.getint64(0),
//                name = reader.isdbnull(1)
//                    ? null
//                    : reader.getstring(1)
//            };
//        }

//        public async task<bool> isallowedfordocumenttypeasync(
//    long propertytypeid,
//    long documenttypeid,
//    cancellationtoken cancellationtoken = default)
//        {
//            const string query = """
//        select cast(
//            case when exists
//            (
//                select 1
//                from dbo.tbl_document_type_property_types
//                where property_type_id = @propertytypeid
//                  and document_type_id = @documenttypeid
//            )
//            then 1 else 0 end
//        as bit);
//        """;

//            await using var connection =
//                _connectionfactory.createconnection();

//            await connection.openasync(cancellationtoken);

//            await using var command = connection.createcommand();

//            command.commandtext = query;

//            command.parameters.add(
//                "@propertytypeid",
//                sqldbtype.bigint).value = propertytypeid;

//            command.parameters.add(
//                "@documenttypeid",
//                sqldbtype.bigint).value = documenttypeid;

//            var result = await command
//                .executescalarasync(cancellationtoken);

//            return (bool)result!;
//        }
//    }
//}
