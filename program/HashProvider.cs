using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;

namespace Event_Map
{
    public static class HashProvider
    {
        public static string HashPassword(string password)
        {
            //Creat an hash
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            //// Compares the plaintext password with the stored hash
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
