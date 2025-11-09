using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal interface IEventDatabase
    {

        void SaveEvent(Event e)
        {

        }

        List<Event> LoadEvents();

        void DelateEvent(int eventID)
        {

        }
        void SaveUserEvent(int UserID, int EventID)
        {

        }
        void RemoveUserEvent(int UserID, int EventID)
        {

        }
    }
}
