namespace Event_Map
{
    // The contract for user persistence operations.
    internal interface IUserDatabase
    {
        /// <summary>
        /// Saves a new user or updates an existing user to the database.
        /// </summary>
        /// <param name="user">The RegisteredUser object to save.</param>
        /// <returns>True if the save/update operation was successful.</returns>
        bool SaveUser(RegisteredUser user);
        public RegisteredUser LoginUser(string email, string plainPassword);

        /// <summary>
        /// Loads a single RegisteredUser object based on their unique UserId.
        /// </summary>
        /// <param name="userId">The ID of the user to load.</param>
        /// <returns>A RegisteredUser object or null if not found.</returns>
        RegisteredUser LoadUser(int userId);

        /// <summary>
        /// Permanently deletes a user record from the database.
        /// </summary>a
        /// <param name="userId">The ID of the user to delete.</param>
        /// <returns>True if the deletion was successful.</returns>
        bool DeleteUser(int userId);
        (int userId, string storedHash, string role, string name, bool success) GetUserCredentialsByEmail(string email);

    }
}