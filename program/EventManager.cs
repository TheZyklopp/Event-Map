using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GMap.NET;

namespace Event_Map
{
    internal class EventManager
    {

        // Assumption: Database is injected via an interface for loose coupling.
        public IEventDatabase Database { get; set; }
        // Note: IEventDatabase must have a method to delete by ID, e.g., DeleteEvent(int eventID).

        // Database abstraction used to store and load events
        private readonly IEventDatabase _database;

        // Optional in-memory list of events (cache)
        private readonly List<Event> _events = new();

        


        // Constructor: EventManager gets the database from outside (Dependency Injection)
        internal EventManager(IEventDatabase database)
        {
            _database = database;
        }
        // Load all events (used to show events in the UI)
        internal List<Event> LoadEvents()
        {
            return _database.LoadEvents();
        }

        public bool SaveUserEvent(RegisteredUser participantUser, Event e)
        {
            if (participantUser == null || e == null)
                return false;

            if (_database.IsUserRegisteredForEvent(participantUser.UserId, e.EventId))
                return false;

            _database.SaveUserEvent(participantUser.UserId, e.EventId);
            e.AddPaticipant(participantUser);

            return true;
        }

        // Add a new event and save it to the database
        internal Event AddEvent(Event e, int createdByUserId)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e));
            if (string.IsNullOrWhiteSpace(e.Title))
                throw new ArgumentNullException("Titel must not be empty.", nameof(e));

            //Save to SQL database
            _database.SaveEvent(e, createdByUserId);

            // Save in Local (optional)
            _events.Add(e);

            return e;

        }
        internal void DeleteEvent(int eventId)
        {
            _database.DeleteEvent(eventId);


            // reomve from the Local List 
            _events.RemoveAll(ev => ev.EventId == eventId);

        }
        // Get a single event by id
        internal Event GetEventById(int eventId)
        {
            return _database.GetEventById(eventId);
        }
    }

}


