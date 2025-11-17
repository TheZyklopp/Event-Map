using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class Guest : IUser
    {
        public virtual string GetRole() { return "Guest"; }

        public List<Event> BrowseEvents()
        {
            // Logic to return events
            return new List<Event>();
        }

        // Turns a Guest into a RegisteredUser
        public RegisteredUser RegisterAccount(string name, string password)
        {
            return new RegisteredUser { Username = name };
        }
    }
}
