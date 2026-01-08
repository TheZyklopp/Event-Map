using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal interface IEventDatabase
    {

        // Inserts a new event into the dateabase
        void SaveEvent(Event e, int createdByUserId);
        


        // Loads all envents
        List<Event> LoadEvents();

        //Remove an event from the database
        public void DeleteEvent(int eventId);


        // Adds a user to an event 
        void SaveUserEvent(int UserID, int EventID);
         

        // Removes a user from an event
        void RemoveUserEvent(int UserID, int EventID);
        

        // Loads a single event by its ID
        Event GetEventById(int eventId);

        bool IsUserRegisteredForEvent(int userId, int eventId);


    }
}
