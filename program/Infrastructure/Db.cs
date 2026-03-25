using System;
using MySqlConnector;

namespace Event_Map.Infrastructure;

internal static class Db
{
    internal const string ConnectionStringEnvVar = "EVENTMAP_DB_CONNECTION_STRING";

    internal static MySqlConnection CreateConnection() => new(GetRequiredConnectionString());

    private static string GetRequiredConnectionString()
    {
        Env.LoadDotEnvIfPresent();

        var connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvVar);
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            return connectionString;
        }

        throw new InvalidOperationException(
            $"Missing database connection string. Set the environment variable '{ConnectionStringEnvVar}' " +
            "(recommended via a local .env file). See README.md for details.");
    }
}
