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

        public void ShowOneEventOnMap(string eventID, MapController mapController)
        {
            PointLatLng coordinates = coordinateService.GetOneCoordinateFromDB(eventID);
            mapController.CreateMarkerOnMap(coordinates, "red");
        }

        public void ShowAllEventsOnMap(MapController mapController)
        {
            List<PointLatLng> coordinateList = coordinateService.GetAllCoordinatesFromDB();
            foreach (PointLatLng coordinate in coordinateList)
            {
                mapController.CreateMarkerOnMap(coordinate, "red");
            }

        }

    }
}
