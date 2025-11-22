using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class RegisteredUser : IUser
    {
        public int userID { get; set; }
        public string name { get; set; }
        public double latitude {  get; set; }
        public double longitude {  get; set; }
        public List<Event> joinedEvents { get; } = new List<Event>();

        public string GetRole()
        {
            return "RegisteredUser";
        }
        public string GetName()
        {
            return name;
        }
        public (double, double) GetLocation() 
        {
            return(latitude, longitude);
        }
        public List<Event> BrowseEvents() 
        {
            return joinedEvents;
        }
        public void JoinEvent(Event e) 
        {
            if (!joinedEvents.Contains(e))
            joinedEvents.Add(e);
        }
        public void LeaveEvent(Event e) { }
        public List<Event> GetJoinedEvents() 
        {
            return joinedEvents.ToList();        
        }
        public Admin PromoteToAdmin()
        {
            return new Admin
            {
                userID = userID,
                name = this.name,
                latitude = this.latitude,
                longitude = this.longitude,
            };
        }
    }
}
