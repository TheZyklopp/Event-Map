using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class Event
    {

        public string Title{get; set;}
        public string Description{get; set;}

        public DateTime Date{get; set;}

        public string Location {get; private set;}

        private List<RegisteredUser> participants = new List<RegisteredUser>();


        public Event(string title, string description, DateTime date, string location)
        {
            Title = title;
            Description = description;
            Date = date;
            Location = location; 
        }

        public void AddPaticipant(RegisteredUser user)
            // If the user is not yrt logged in, add him
        {
            if (!participants.Contains(user))
                participants.Add(user);


        }

        public void RemovePaticipant(RegisteredUser user)
            // if they are already logged in, remove them 
        {
            participants.Remove(user);

        }
    }
}
