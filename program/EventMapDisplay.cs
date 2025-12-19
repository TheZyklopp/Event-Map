using GMap.NET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class EventMapDisplay
    {
        EventCoordinateService coordinateService = new EventCoordinateService();

        //if you input one ID of an event from the database the function will create a marker on the map
        public void ShowOneEventOnMap(string eventID, MapController mapController)
        {
            PointLatLng coordinates = coordinateService.GetOneCoordinateFromDB(eventID);
            mapController.CreateMarkerOnMap(coordinates, "red");
        }

        //when this function is executed every event from the database appears as a red marker on the map
        public void ShowAllEventsOnMap(MapController mapController)
        {
            List<PointLatLng> coordinateList = coordinateService.GetAllPublicEventCoordinatesFromDB();
            foreach (PointLatLng coordinate in coordinateList)
            {
                if(coordinate.Lat != 0 && coordinate.Lng != 0)
                {
                    mapController.CreateMarkerOnMap(coordinate, "red");
                }
               
            }

        }

    }
}
