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
            // Generiert einen Hash mit einem intern verwalteten Salt
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            // Vergleicht das Klartext-Passwort mit dem gespeicherten Hash
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
