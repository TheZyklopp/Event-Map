using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace Event_Map
{
    // Concrete implementation of IUserDatabase, responsible for SQL operations on dbo.Users.
    internal class UserDatabaseManager : IUserDatabase
    {

        private readonly string _connectionString = "Server=91.65.184.173;Port=3306;Database=eventmapdb;User ID=eventuser;Password=TestPasswort123!;SslMode=None;";

        public bool SaveUser(RegisteredUser user)
        {
            // Implementation for INSERT (Registration, if UserId == 0) or UPDATE (if UserId > 0)
            if (user.UserId == 0)
            {
                // INSERT/Registration logic
                string sqlQuery = @"
                    INSERT INTO RegisteredUsers (Name, Email, PasswordHash, Role)
                    VALUES (@Name, @Email, @PasswordHash, @Role);
                ";

                using var connection = new MySqlConnection(_connectionString);
                using var command = new MySqlCommand(sqlQuery, connection);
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
                    catch (MySqlException ex)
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



        // using gemeni to Handles the full user login process: retrieves credentials, verifies password, and loads the user object.
        public RegisteredUser LoginUser(string email, string plainPassword)
        {
            // 1. Retrieve necessary data (UserId, Hash, Role, Name) from the database using the provided email.
            var credentials = GetUserCredentialsByEmail(email);

            if (!credentials.success)
            {
                // User not found or a database error occurred during retrieval.
                return null;
            }

            // 2. Verify the plain-text password against the stored hash using the secure HashProvider.
            if (HashProvider.VerifyPassword(plainPassword, credentials.storedHash))
            {
                // Password is correct. The credentials tuple now holds the UserId and Role.

                // 3. Load the full user object using the previously retrieved UserId.
                // NOTE: The LoadUser(userId) method you provided already handles the dynamic creation
                // of either a RegisteredUser or an Admin object based on the 'Role' string.
                return LoadUser(credentials.userId);
            }
            else
            {
                // Password verification failed.
                return null;
            }
        }
        public RegisteredUser LoadUser(int userId)
        {
            // SQL command to retrieve all user fields based on UserId, including the critical 'Role' column.
            string sqlQuery = @"
                SELECT Name, Email, PasswordHash, Role
                FROM RegisteredUsers
                WHERE UserId = @UserId;
            ";
            using var connection = new MySqlConnection(_connectionString);
            using var command = new MySqlCommand(sqlQuery, connection);
            {
                command.Parameters.AddWithValue("@UserId", userId);

                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // 1. Read all required data fields from the database reader
                            string name = reader.GetString(reader.GetOrdinal("Name"));
                            string email = reader.GetString(reader.GetOrdinal("Email"));
                            string passwordHash = reader.GetString(reader.GetOrdinal("PasswordHash"));

                            // KEY STEP: Read the user's role string from the database
                            string role = reader.GetString(reader.GetOrdinal("Role"));

                            // 2. DYNAMIC OBJECT INSTANTIATION (Role-Based Access Control)
                            // We check the role read from the database to create the correct C# class.
                            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                            {
                                // If the role is 'Admin', create an Admin object, which inherits all special rights.
                                // The Admin constructor handles setting the 'Role' property to "Admin".
                                return new Admin(userId, name, email, passwordHash);
                            }
                            else
                            {
                                // For all other roles (e.g., 'RegisteredUser'), create the base object.
                                // The base constructor sets the Role property with the value read from the DB.
                                return new RegisteredUser(userId, name, email, passwordHash, role);
                            }
                        }
                        else
                        {
                            return null; // User not found
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    // Log the exception for debugging purposes
                    System.Diagnostics.Debug.WriteLine($"LoadUser error: {ex.Message}");
                    return null;
                }
            }
        }





        public bool DeleteUser(int userId)
        {
            // SQL command for deleting a user record
            string sqlQuery = @"DELETE FROM RegisteredUsers WHERE UserId = @UserId;";

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            using (MySqlCommand command = new MySqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (MySqlException ex)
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
            string sqlQuery = @"
                SELECT UserId, PasswordHash, Role, Name
                FROM RegisteredUsers
                WHERE Email = @Email;
            ";
            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            using (MySqlCommand command = new MySqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@Email", email);

                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32(reader.GetOrdinal("UserId"));
                            string storedHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
                            string role = reader.GetString(reader.GetOrdinal("Role"));
                            string name = reader.GetString(reader.GetOrdinal("Name"));

                            return (userId, storedHash, role, name, true);
                        }
                        else
                        {
                            return (0, null, null, null, false);
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Login credentials retrieval error: {ex.Message}");
                    return (0, null, null, null, false);
                }
            }
        }
    }
}
