using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class RegisteredUser /*: IUser*/
    {
        public int userID;
        public string name;
        public double latitude;
        public double longitude;
        public List<Event> joinedEvents = new List<Event>();

        //public string GetRole();
        //public string GetName();
        //public (double, double) GetLocation() { }
        //public List<Event> BrowseEvents() { }
        public void JoinEvent(Event e) { }
        public void LeaveEvent(Event e) { }
        //public List<Event> GetJoinedEvents() { }
        //public Admin PromoteToAdmin();
    }
}
