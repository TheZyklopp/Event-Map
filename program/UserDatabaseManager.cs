using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    // Concrete implementation of IUserDatabase, responsible for SQL operations on dbo.Users.
    internal class UserDatabaseManager : IUserDatabase
    {

        private readonly string _connectionString = "Server=tcp:eventmap-sqlserver.database.windows.net,1433;Initial Catalog=eventmapdb;Persist Security Info=False;User ID=sqladmin;Password=XvME253g00C5;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

        public bool SaveUser(RegisteredUser user)
        {
            // Implementation for INSERT (Registration, if UserId == 0) or UPDATE (if UserId > 0)
            if (user.UserId == 0)
            {
                // INSERT/Registration logic
                string sqlQuery = @"
                    INSERT INTO dbo.Users (Name, Email, PasswordHash, Role) 
                    VALUES (@Name, @Email, @PasswordHash, @Role)
                ";

                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand(sqlQuery, connection))
                {
                    command.Parameters.AddWithValue("@Name", user.Name);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    command.Parameters.AddWithValue("@Role", user.GetRole());

                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Registration database error: {ex.Message}");
                        return false;
                    }
                }
            }
            else
            {
                // UPDATE logic for existing users (omitted for brevity)
                return false;
            }
        }

        public RegisteredUser LoadUser(int userId)
        {
            // SQL command to retrieve all user fields based on UserId
            string sqlQuery = "SELECT Name, Email, PasswordHash, Role FROM dbo.Users WHERE UserId = @UserId";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Implementation to initialize and return the RegisteredUser object
                            // NOTE: Proper object initialization logic is required here.
                            return new RegisteredUser { Name = reader.GetString(0), Email = reader.GetString(1) };
                        }
                        else
                        {
                            return null; // User not found
                        }
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"LoadUser error: {ex.Message}");
                    return null;
                }
            }
        }

        public bool DeleteUser(int userId)
        {
            // SQL command for deleting a user record
            string sqlQuery = "DELETE FROM dbo.Users WHERE UserId = @UserId";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Deletion database error: {ex.Message}");
                    return false;
                }
            }
        }

        // --- Concrete Implementation Detail (Necessary for Login, outside the IUserDatabase contract) ---

        /// <summary>
        /// Retrieves the stored credentials and role for a user based on their email for login verification.
        /// </summary>
        public (int userId, string storedHash, string role, string name, bool success) GetUserCredentialsByEmail(string email)
        {
            // SQL command to retrieve necessary data for login verification
            string sqlQuery = "SELECT UserId, PasswordHash, Role, Name FROM dbo.Users WHERE Email = @Email";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@Email", email);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32(0);
                            string storedHash = reader.GetString(1);
                            string role = reader.GetString(2);
                            string name = reader.GetString(3);

                            return (userId, storedHash, role, name, true);
                        }
                        else
                        {
                            return (0, null, null, null, false);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Login credentials retrieval error: {ex.Message}");
                    return (0, null, null, null, false);
                }
            }
        }
    }
}
