using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class UserDatabaseManager
    {
        public void SaveUser(RegisteredUser user) { }
        public RegisteredUser LoadUser(int userID) { return new RegisteredUser(); }
        public void DeleteUser(int userID) { }
    }
}
