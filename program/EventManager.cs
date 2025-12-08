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
        EventCoordinateService coordinateService = new EventCoordinateService();

        public void ShowOneEventOnMap (string eventID, MapController mapController)
        {
            PointLatLng coordinates = coordinateService.GetOneCoordinateFromDB (eventID);
            mapController.CreateMarkerOnMap(coordinates, "red");
        }

        public void ShowAllEventsOnMap (MapController mapController)
        {
            List<PointLatLng> coordinateList = coordinateService.GetAllCoordinatesFromDB();
            foreach (PointLatLng coordinate in coordinateList)
            {
                mapController.CreateMarkerOnMap (coordinate, "red");
            }

        }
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

        public void SaveUserEvent(RegisteredUser participantionUser, Event e)
        {
            
        }
        // Add a new event and save it to the database
        internal Event AddEvent(Event e)
        {
            if (e == null) 
                throw new ArgumentNullException(nameof(e));  
            if (string.IsNullOrWhiteSpace(e.Title))
                throw new ArgumentNullException("Titel must not be empty.",nameof(e));

            //Save to SQL database
            _database.SaveEvent(e);
            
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


