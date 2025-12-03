using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class EventManager
    {
        // Assumption: Database is injected via an interface for loose coupling.
        public IEventDatabase Database { get; set; }
        // Note: IEventDatabase must have a method to delete by ID, e.g., DeleteEvent(int eventID).

        public EventManager(IEventDatabase db)
        {
            this.Database = db;
        }
        //public List<Event> LoadEvents()
        //{

        //}
        public void SaveUserEvent(RegisteredUser participantionUser, Event e)
        {

        }
        public void AddEvent(string adress)
        {


        }
        public void DeleteEvent(Event e)
        {
            if (this.Database == null)
            {
                throw new InvalidOperationException("Database connection not initialized in EventManager.");
            }

            // 1. Extract the unique identifier (ID) from the Event object.
            int eventID = e.EventId;

            // 2. Logging the request with full event details (optional but helpful).
            Console.WriteLine($"EventManager: Received delete request for Event '{e.Title}' (ID: {eventID}).");

            // 3. Delegation to the database layer:
            // The manager instructs the database interface to perform the operation.
            this.Database.DelateEvent(eventID);

            // 4. Logging success
            Console.WriteLine($"EventManager: Event ID {eventID} successfully removed from DB.");

            // Optional: Further logic to remove the event from any active list or cache 
            // the MapController might be using.
        }
    }

}


