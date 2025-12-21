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
        public void ShowAllEventsOnMap(string eventID, MapController mapController)
        {
            mapController.ClearAllMarkers();

            List<(string Id, PointLatLng Coordinates)> coordinateList = coordinateService.GetAllEventIdsWithCoordinates()
                .Select(t => (t.Id, t.Coordinates))
                .ToList();

            foreach (var (id, coordinate) in coordinateList)
            {
                mapController.CreateMarkerOnMap(coordinate, "red", id);
            }

        }

        public void ShowEventsOnMap(MapController mapController, DateTime? date, IEnumerable<string>? categories)
        {
            if(mapController == null)
            {
                return;
            }

            mapController.ClearAllMarkers();

            var items = coordinateService.GetAllEventIdsWithCoordinatesAndDateRange();

            bool showAllCategories = categories == null || !categories.Any();
            HashSet<string>? normalizedCategories = null;

            if (!showAllCategories)
            {
                normalizedCategories = new HashSet<string>(categories.Select(c => c.Trim()), StringComparer.OrdinalIgnoreCase);
            }

            foreach(var (id, coordinate, start, end) in items)
            {
                if (date.HasValue)
                {
                    if(!start.HasValue)
                    {
                        continue;
                    }

                    var startDate = start.Value.Date;
                    var endDate = end?.Date ?? startDate;

                    if(!(date.Value.Date >= startDate && date.Value.Date <= endDate))
                    {
                        continue;
                    }
                }

                if (!showAllCategories)
                {
                    var category = coordinateService.GetCategoryById(id) ?? string.Empty;

                    if (string.IsNullOrWhiteSpace(category) || !normalizedCategories!.Contains(category.Trim()))
                    {
                        continue;
                    }
                }

                // mapController.CreateMarkerOnMap(coordinate, "red", id);

                mapController.CreateColorfulMarkerOnMapDependingOnCategory(coordinate, id);
            }
        }

        public void ShowEventsOnMapForDate(MapController mapController, DateTime date)
        {
            ShowEventsOnMap(mapController, date, null);
        }


        public void ShowEventsOnMapByCategories(MapController mapController, IEnumerable<string> categories)
        {
            ShowEventsOnMap(mapController, null, categories);
        }
    }
}
