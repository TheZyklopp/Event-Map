using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal interface IUserDatabase
    {
        void SaveUser(RegisteredUser user);
        RegisteredUser LoadUser(int userID);
        void DeleteUser(int userID);
    }
}
