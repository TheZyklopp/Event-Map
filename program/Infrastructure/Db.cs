using MySqlConnector;

namespace Event_Map.Infrastructure;

internal static class Db
{
    internal const string ConnectionString = "Server=91.65.184.173;Port=3306;Database=eventmapdb;User ID=eventuser;Password=TestPasswort123!;SslMode=None;";

    internal static MySqlConnection CreateConnection() => new(ConnectionString);
}
