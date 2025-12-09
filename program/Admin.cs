using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class Admin : RegisteredUser
    {

        public Admin(int userId, string name, string email, string passwordHash)
            : base(userId, name, email, passwordHash, "Admin")
        {
        }

        public Admin():base("Admin")
        {
        }


        public string GetRole()
        {  return "Admin"; }
        public void CreateEvent(Event e) { }
        public void EditEvent(Event e) { }
        public void DeleteEvent(int eventID) { }
    }
}
