using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class EventManager
    {

        public List<Event> LoadEvents()
        {
            return events;
        }
        public void SaveUserEvent(RegisteredUser participantionUser, Event e)
        {

        }
        public void AddEvent(Event e)
        {
            events.Add(e);

        }
        public void DeleteEvent(Event e)
        {

        }
        private List<Event> events = new List<Event>();

    }
}

