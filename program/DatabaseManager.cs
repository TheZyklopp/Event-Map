using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Event_Map
{
    internal class DatabaseManager : IEventDatabase
    {

        private readonly string _connectionString;

        //Constructor receives the connection string once and stores it
        public DatabaseManager(string connectionString)
        {
            _connectionString = connectionString;
        }
        //Insert a new Event into the Events table
        public void SaveEvent(Event e)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            const string sql = @"
            INSERT INTO [dbo].[dbo.UserEvents]
            ([Title], [Description], [Latitude], [Longitude],
            [Date], [Category], [Link])
            VALUES
            (@Title, @Description, @Latitude, @Longitude,
            @Date, @Category, @Link);";

            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Title", (object?)e.Title ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", (object?)e.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Latitude", e.Latitude);
            cmd.Parameters.AddWithValue("@Longitude", e.Longitude);
            cmd.Parameters.AddWithValue("@Date", e.Date);
            cmd.Parameters.AddWithValue("@Category", (object?)e.Category ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Link", (object?)e.Link ?? DBNull.Value);

            cmd.ExecuteNonQuery();

        }

        public void DeleteEvent(int eventId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            const string sql = @"DELETE FROM [dbo].[UserEvents] WHERE [EventId] = @id;";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", eventId);

            cmd.ExecuteNonQuery();
        }

        //Add a user to an event
        public void SaveUserEvent(int UserID, int EventID)
        {
            using var conn= new SqlConnection(_connectionString);
            conn.Open();
            string sql = @"
        IF NOT EXISTS (
         SELECT 1 FROM [dbo].[EventTeilnahme]
            WHERE [UserId] = @uid AND [EventId] = @eid
         )
             BEGIN
             INSERT INTO [dbo].[EventTeilnahme] ([UserId], [EventId], [ZugesagtAm])
             VALUES (@uid, @eid, SYSDATETIME());
             END";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", UserID);
            cmd.Parameters.AddWithValue("@eid", EventID);

            cmd.ExecuteNonQuery();

        }

        //Remove a user from an event 
        public void RemoveUserEvent(int userId, int eventId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            const string sql = @"
            DELETE FROM [dbo].[EventTeilnahme]
            WHERE [UserId] = @uid AND [EventId] = @eid;";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@eid", eventId);

            cmd.ExecuteNonQuery();
        }

        public List<Event> LoadEvents()
        {
            var events = new List<Event>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            const string sql = @"
            SELECT [EventId], [Title], [Description],
            [Latitude], [Longitude], [Date],
            [Category], [Link]
            FROM [dbo].[Events];";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var ev = new Event
                {
                    EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
                    Title = reader["Title"] as string,
                    Description = reader["Description"] as string,
                    Latitude = Convert.ToDouble(reader["Latitude"]),
                    Longitude = Convert.ToDouble(reader["Longitude"]),
                    Date = (DateTime)reader["Date"],
                    Category = reader["Category"] as string,
                    Link = reader["Link"] as string
                };
                events.Add(ev);
            }
            return events;
        }

        public Event GetEventById(int eventId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = @"SELECT [EventId], [Description], [Latitude],[Longitude], [Date], [Category], [Link], 
            FROM[dbo].[Events]
            WHERE [EventId]= qid;";

            using var cmd= new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", eventId);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;
            return new Event
            {
                EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
                Title = reader["Title"] as string,
                Description = reader["Description"] as string,
                Latitude = Convert.ToDouble(reader["Latitude"]),
                Longitude = Convert.ToDouble(reader["Longitude"]),
                Date = (DateTime)reader["Date"],
                Category = reader["Category"] as string,
                Link = reader["Link"] as string
            };
            
        }
    }
}
