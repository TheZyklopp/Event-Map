using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET;
using GMap.NET.WindowsForms.Markers;

namespace Event_Map
{
    internal class MapController
    {
        private IUser currentUser;
        private UserLocationService locationService;
        private EventManager eventManager;
        private GMapControl gmap = new GMapControl();
        private GMapOverlay markerOverlay; // Overlay for marker in CreateMarkerOnMap (doesn't work without it)
        private Dictionary<string, GMarkerGoogleType> markerColorDict = new Dictionary<string, GMarkerGoogleType> // Dictionary for MarkerColors
        {
            {"red", GMarkerGoogleType.red },
            {"blue", GMarkerGoogleType.blue },
            {"green", GMarkerGoogleType.green },
            {"orange",GMarkerGoogleType.orange },
            {"purple", GMarkerGoogleType.purple },
            {"pink", GMarkerGoogleType.pink },
            {"yellow", GMarkerGoogleType.yellow },
        };

        private GMapOverlay overlayForMarkers = new GMapOverlay("markerOverlay");
     

        //ChatGPT Prompt: "was ist die Grundkonfiguration einer GMap Karte"
        //function should be executed when Startseite loads
        public void ShowMap(Control mapParentObj)
        {
            //gmap = new GMapControl(); //creates a new object of GMapControl to use functions from GMap
            gmap.Parent = mapParentObj; //uses a Control object as a "paintBox" to draw the map inside there
            gmap.Dock = DockStyle.Fill; //uses parent borders as borders where to draw (.Fill uses all borders)

            GMaps.Instance.Mode = AccessMode.ServerOnly; //allows GMap to use Maps from the Internet
            gmap.MapProvider = GMapProviders.OpenStreetMap; // uses GoogleMaps as a MapProvider

            //allows to Zoom in and out of the map (without this zoom doesnt work properly)
            gmap.MinZoom = 10; //min Zoom if you set higher you cannot zoom out as far
            gmap.MaxZoom = 20; //max Zoom if set higher you can zoom closer
            gmap.Zoom = 11; // default Zoom Settings

            //using Berlin Coordinates as a starting position on the map (https://www.mapcoordinates.net/)
            gmap.Position = new PointLatLng(52.518847, 13.408105);

            //Map draging functions (allows draging)
            gmap.DragButton = MouseButtons.Left; //sets left mouse buttons to be able to drag the map

            gmap.ShowCenter = false;

            // CreateMarkerOnMap
            //markerOverlay = new GMapOverlay("markerOverlay"); // creates new GMapOverlay for markers
            gmap.Overlays.Add(overlayForMarkers); // adds overlay for markers to gmap
        }

        //ChatGPT Prompt: "wie setzt man in gmap ein marker auf einer karte"
        public void CreateMarkerOnMap (PointLatLng coordinates, string markerColor)
        {
            GMarkerGoogleType selectedColor = GMarkerGoogleType.red; // red is default color, if the string is not a key of the Dictionary

            // if the entered string for markerColor is a key of the markerColorDictionary, use the value of the Dictionary for selectedColor
            if (markerColorDict.ContainsKey(markerColor))
            {
                selectedColor = markerColorDict[markerColor];
            }

            GMarkerGoogle marker = new GMarkerGoogle (coordinates, selectedColor); //defines marker pos. and color
            overlayForMarkers.Markers.Add(marker);// adds marker to overlay
            //gmap.Position = coordinates; // camera jumps to new created point

        }



        //public void SetCurrentUser(IUser u) { }
        //public void ShowUserLocation() { }
        //public void ShowNearbyEvents(List<Event> events) { }
        //public void AddEventForUser(Event e) { }
        //public void OnEventClicked(Event e) { }
        //public void OnLogin(string username, string password) { }
        //public void OnAdminDeleteEvent(int eventID) { }
        //public void ShowRoute(Event e) { }
    }
}

