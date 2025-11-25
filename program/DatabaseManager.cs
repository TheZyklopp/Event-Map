using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class DatabaseManager : IEventDatabase
    {

        private readonly string _connectionString;

        public DatabaseManager(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void SaveEvent(Event e)
        {

        }

        public void DeleteEvent(Event e)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string sql = @"DELETE FROM [dbo].[BerlinEvents] WHERE [Id] = @id;";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", eventId);

            cmd.ExecuteNonQuery();

        }

        public void SaveUserEvent(int UserID, int EventID)
        {

        }

        public void RemoveUSerEvent(int UserID, int EventID)
        {

        }

        // Loads all events from the BerlinEvents table
        public List<Event> LoadEvent()
        {
            var events = new List<Event>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = @"SELECT [Id], [OriginalId], [Kategorie], [Bezirk], [Bezeichnung],
       [Strasse], [PLZ], [Von], [Bis], [Zeit],
       [Veranstalter], [Mail], [WWW], [Barrierefreiheit], [Bemerkungen]
FROM [dbo].[BerlinEvents];";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                // Create event object
                var ev = new Event
                {

                    /*Id = reader.GetInt32(reader.GetOrdinal("Id")),
                     OriginalId = reader["OriginalId"] as string,
                     Kategorie = reader["Kategorie"] as string,
                     Bezirk = reader["Bezirk"] as string,
                     Bezeichnung = reader["Bezeichnung"] as string,
                     Strasse = reader["Strasse"] as string,
                     PLZ = reader["PLZ"]?.ToString(),
                     Von = reader["Von"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["Von"],
                     Bis = reader["Bis"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["Bis"],
                     Zeit = reader["Zeit"] as string,
                     Veranstalter = reader["Veranstalter"] as string,
                     Mail = reader["Mail"] as string,
                     WWW = reader["WWW"] as string,
                     Barrierefreiheit = reader["Barrierefreiheit"] as string,
                     Bemerkungen = reader["Bemerkungen"] as string
                    */

                };
                events.Add(ev);

            }
            return events;
        }
    }
}
