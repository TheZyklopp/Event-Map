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

        }

    }
}

