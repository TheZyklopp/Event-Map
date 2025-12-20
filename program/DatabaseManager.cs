using GMap.NET.MapProviders;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic.ApplicationServices;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Event_Map
{
    internal class DatabaseManager : IEventDatabase
    {
        private readonly string _connectionString =
        "Server=91.65.184.173;Port=3306;Database=eventmapdb;User ID=eventuser;Password=TestPasswort123!;SslMode=None;";



        //Insert a new Event into the Events table
        public void SaveEvent(Event e, int createdByUserId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string sql = @"
            INSERT INTO UserCreatedEvents
            (Title, Description, Latitude, Longitude, EventDate, Category, Link, CreatedByUserId,ParticipantLimit)
            VALUES
            (@Title, @Description, @Latitude, @Longitude, @EventDate, @Category, @Link, @CreatedByUserId, @ParticipantLimit);
            SELECT LAST_INSERT_ID();
            ";
            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Title", (object?)e.Title ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", (object?)e.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Latitude", e.Latitude);
            cmd.Parameters.AddWithValue("@Longitude", e.Longitude);
            cmd.Parameters.AddWithValue("@EventDate", e.Date);
            cmd.Parameters.AddWithValue("@Category", (object?)e.Category ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Link", string.IsNullOrWhiteSpace(e.Link) ? "" : e.Link);
            cmd.Parameters.AddWithValue("@CreatedByUserId", createdByUserId);
            cmd.Parameters.AddWithValue("@ParticipantLimit", e.ParticipantLimit);


            object result = cmd.ExecuteScalar();
            e.EventId = Convert.ToInt32(result);

        }

        public void DeleteEvent(int eventId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string sql = @"DELETE FROM UserCreatedEvents WHERE EventId = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", eventId);

            cmd.ExecuteNonQuery();
        }

        //Add a user to an event
         public void SaveUserEvent(int UserID, int EventID)
         {
             using var conn = new MySqlConnection(_connectionString);
             conn.Open();
            const string sql = @"
            INSERT INTO UserEventParticipants (UserId, EventId)
            VALUES (@uid, @eid);
            ";

            using var cmd = new MySqlCommand(sql, conn);
             cmd.Parameters.AddWithValue("@uid", UserID);
             cmd.Parameters.AddWithValue("@eid", EventID);

            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
            {
                throw new Exception("Registration failed: no row inserted.");
            }

        }

        

        //Remove a user from an event 
        public void RemoveUserEvent(int userId, int eventId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string sql = @"
            DELETE FROM UserEventParticipants
            WHERE UserId = @uid AND EventId = @eid;
            ";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@eid", eventId);

            cmd.ExecuteNonQuery();
        }

        public List<Event> LoadEvents()
        {
            var events = new List<Event>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            const string sql = @"
            SELECT EventId, Title, Description, Latitude, Longitude,
                   EventDate, Category, Link, CreatedByUserId
            FROM UserCreatedEvents;
            ";
            using var cmd = new MySqlCommand(sql, conn);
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
                    Date = (DateTime)reader["EventDate"],
                    Category = reader["Category"] as string,
                    Link = reader["Link"] as string
                };
                events.Add(ev);
            }
            return events;
        }

        public Event GetEventById(int eventId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            const string sql = @"
            SELECT EventId, Title, Description, Latitude, Longitude,
                   EventDate, Category, Link, CreatedByUserId
            FROM UserCreatedEvents
            WHERE EventId = @id
            LIMIT 1;
            ";
            using var cmd = new MySqlCommand(sql, conn);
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
                Date = (DateTime)reader["EventDate"],
                Category = reader["Category"] as string,
                Link = reader["Link"] as string
            };

        }


        // Checks whether a user is already registered for an event.
        // Uses the UserEventParticipants table.
        public bool IsUserRegisteredForEvent(int userID, int evenId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            const string sql = @"
            SELECT COUNT(*)
            FROM UserEventParticipants
            WHERE UserId = @uid AND EventId = @eid;
            ";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", userID);
            cmd.Parameters.AddWithValue("@eid", evenId);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
        
            return count > 0;
        }


    }
}
