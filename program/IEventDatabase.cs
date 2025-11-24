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
        // Inserts a new event into the dateabase
        {

        }

        List<Event> LoadEvents();
        // Loads all envents from SQL

        void DelateEvent(int eventID)
         //Remove an event from the database
        {

        }
        void SaveUserEvent(int UserID, int EventID)
            // Adds a user to an event  
        {

        }
        void RemoveUserEvent(int UserID, int EventID)
        // Removes user Participation
        {

        }
    }
}
