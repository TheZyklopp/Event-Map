using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal interface IUser
    {
        
        string GetRole();
        List<Event> BrowseEvents();
        public string Name { get; }
        public string Email { get;  }
        public string Role { get; }
    }
}
