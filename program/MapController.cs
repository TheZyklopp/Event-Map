using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Microsoft.Extensions.Logging;
using System.Drawing; // Required for Pen and Color

namespace Event_Map
{
    internal class MapController
    {
        private PointLatLng? _userHomeLocation = null;

        // Public property to access the home location from Startseite
        public PointLatLng? UserHomeLocation
        {
            get => _userHomeLocation;
            set => _userHomeLocation = value;
        }
        private IUser _currentUser;
        private UserLocationService _locationService;
        private EventManager _eventManager;
        private EigEventInfo _currentUserInfoWindow = null;
        private GMapControl _gmap = new GMapControl();
        private GMapOverlay _markerOverlay = new GMapOverlay("markerOverlay");// Overlay for marker in CreateMarkerOnMap (doesn't work without it)
        private EventCoordinateService _coordinateService = new EventCoordinateService(); // used for CreateColorfulMarkerOnMapDependingOnCategory()
        private Dictionary<string, GMarkerGoogleType> _markerColorDict = new Dictionary<string, GMarkerGoogleType> // Dictionary for MarkerColors
        {
            {"red", GMarkerGoogleType.red },
            {"blue", GMarkerGoogleType.blue },
            {"green", GMarkerGoogleType.green },
            {"orange",GMarkerGoogleType.orange },
            {"purple", GMarkerGoogleType.purple },
            {"pink", GMarkerGoogleType.pink },
            {"yellow", GMarkerGoogleType.yellow },
            {"lightblue", GMarkerGoogleType.lightblue},
            {"bluedot", GMarkerGoogleType.blue_dot}
        };
        private Dictionary<string, string> _colorDependingOnCategoryDict = new Dictionary<string, string>
        {
            {"Weihnachtsmarkt", "red" },
            {"Straßenfest", "green" },
            {"Sports", "lightblue"},
            {"Music", "yellow" },
            {"Miscellaneous", "purple" },
            {"Arts & Theatre", "orange" },
        };

        public void SetEventManager(EventManager eventManager)
        {
            _eventManager = eventManager;
        }
        //Field to store the ID of the last clicked event/marker
        private string _lastClickedEventId = null;

        // Public method to retrieve the last clicked ID for external components (like Startseite)
        public string GetLastClickedEventId()
        {
            return _lastClickedEventId;
        }

        public void ClearAllMarkers()
        {
            if(_markerOverlay != null)
            {
                _markerOverlay.Markers.Clear();
            }
        }


        //ChatGPT Prompt: "was ist die Grundkonfiguration einer GMap Karte"
        //function should be executed when Startseite loads
        public void ShowMap(Control mapParentObj)
        {
            //gmap = new GMapControl(); //creates a new object of GMapControl to use functions from GMap
            _gmap.Parent = mapParentObj; //uses a Control object as a "paintBox" to draw the map inside there
            _gmap.Dock = DockStyle.Fill; //uses parent borders as borders where to draw (.Fill uses all borders)

            GMaps.Instance.Mode = AccessMode.ServerOnly; //allows GMap to use Maps from the Internet
            _gmap.MapProvider = GMapProviders.OpenStreetMap; // uses GoogleMaps as a MapProvider

            //allows to Zoom in and out of the map (without this zoom doesnt work properly)
            _gmap.MinZoom = 1; //min Zoom if you set higher you cannot zoom out as far
            _gmap.MaxZoom = 20; //max Zoom if set higher you can zoom closer
            _gmap.Zoom = 11; // default Zoom Settings

            //using Berlin Coordinates as a starting position on the map (https://www.mapcoordinates.net/)
            _gmap.Position = new PointLatLng(52.518847, 13.408105);

            //Map draging functions (allows draging)
            _gmap.DragButton = MouseButtons.Left; //sets left mouse buttons to be able to drag the map

            _gmap.ShowCenter = false;

            _gmap.OnMarkerClick -= Gmap_OnMarkerClick;
            _gmap.OnMarkerClick += Gmap_OnMarkerClick;

            // CreateMarkerOnMap
            //markerOverlay = new GMapOverlay("markerOverlay"); // creates new GMapOverlay for markers
            _gmap.Overlays.Add(_markerOverlay); // adds overlay for markers to gmap
        }

        //ChatGPT Prompt: "wie setzt man in gmap ein marker auf einer karte"
        public void CreateMarkerOnMap (PointLatLng coordinates, string markerColor, string? markerId = null, string? toolTip = null)
        {
            GMarkerGoogleType selectedColor = GMarkerGoogleType.red; // red is default color, if the string is not a key of the Dictionary

            // if the entered string for markerColor is a key of the markerColorDictionary, use the value of the Dictionary for selectedColor
            if (_markerColorDict.ContainsKey(markerColor))
            {
                selectedColor = _markerColorDict[markerColor];
            }

            GMarkerGoogle marker = new GMarkerGoogle (coordinates, selectedColor); //defines marker pos. and color

            if (!string.IsNullOrWhiteSpace(markerId))
            { 
                marker.Tag = markerId;
            }


            if (!string.IsNullOrWhiteSpace(toolTip))
            {
                marker.ToolTipText = toolTip;
                marker.ToolTipMode = MarkerTooltipMode.OnMouseOver;
            }
                           
            if (coordinates.Lat != 0 && coordinates.Lng != 0)
            _markerOverlay.Markers.Add(marker);// adds marker to overlay
            //gmap.Position = coordinates; // camera jumps to new created point

        }
        private void Gmap_OnMarkerClick(GMapMarker item, MouseEventArgs e)
        {
            if (item == null) return;

            var id = item.Tag?.ToString();

            // if ID = number then its a User Event. = true
            // if ID = WM123 then its a Global Event = false
            if (int.TryParse(id, out int createdEventId))
            {
                if (_currentUser is not RegisteredUser regUser)
                {
                    MessageBox.Show("Bitte zuerst einloggen!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_eventManager == null)
                {
                    MessageBox.Show("EventManager ist nicht gesetzt.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var selectedEvent = _eventManager.GetEventById(createdEventId);
                if (selectedEvent == null)
                {
                    MessageBox.Show("Event nicht gefunden.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //close old window when you click on a new one
                if (_currentUserInfoWindow != null && !_currentUserInfoWindow.IsDisposed)
                {
                    _currentUserInfoWindow.Close();
                }

                //interaktive window
                _currentUserInfoWindow = new EigEventInfo(_eventManager, regUser, selectedEvent);
                _currentUserInfoWindow.Show();

                _lastClickedEventId = id;
                return;
            }

            // If no ID is stored attempt to resolve it by matching coordinates
            if (string.IsNullOrWhiteSpace(id))
            {
                try
                {
                    var esc = new EventCoordinateService();
                    var events = esc.GetAllEventIdsWithCoordinates();

                    if (events != null && events.Count > 0)
                    {
                        var lookup = new Dictionary<string, string>(StringComparer.Ordinal);
                        foreach (var ev in events)
                        {
                            lookup[CoordinateKey(ev.Coordinates)] = ev.Id;
                        }

                        var key = CoordinateKey(item.Position);

                        if (lookup.TryGetValue(key, out var foundId))
                        {
                            id = foundId;
                            item.Tag = id;

                            if (item is GMarkerGoogle gm)
                            {
                                gm.ToolTipText = id;
                                gm.ToolTipMode = MarkerTooltipMode.OnMouseOver;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler beim Ermitteln der Event‑ID: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Keine ID bei diesem Marker vorhanden.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Store the resolved ID internally for external access (e.g., for the Route button)
            this._lastClickedEventId = id;

            try
            {
                // --- NEW LOGIC START ---
                // Close existing window if it's already open to prevent multiple windows
                if (_currentInfoWindow != null && !_currentInfoWindow.IsDisposed)
                {
                    _currentInfoWindow.Close();
                }

                // Create the new window instance
                _currentInfoWindow = new EventInfo(id, _currentUser);

                // Use .Show() instead of .ShowDialog() so the main map remains interactive
                _currentInfoWindow.Show();
                // --- NEW LOGIC END ---
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Öffnen der Event-Info: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Generates a string key from latitude/longitude with fixed formatting for dictionary lookup
        private EventInfo _currentInfoWindow = null;
        private static string CoordinateKey(PointLatLng p) => $"{p.Lat:F6}|{p.Lng:F6}";

        public void DeleteMarkerByMarkerTag (string markertag)
        {
            if (_markerOverlay == null) return;

            for (int i = _markerOverlay.Markers.Count - 1; i >= 0; i--)
            {
                if (_markerOverlay.Markers[i] != null && _markerOverlay.Markers[i].Tag != null && _markerOverlay.Markers[i].Tag.ToString() == markertag)
                {
                    _markerOverlay.Markers.RemoveAt(i);
                }
            }
        }


        public void SetCurrentUser(IUser u)
        {
            this._currentUser = u;
        }


        //yazan : asks gemini to do that method
        private GMapOverlay _routeOverlay = new GMapOverlay("routes");

        /// <summary>
        /// Calculates and displays a route between two points on the map.
        /// </summary>
        /// <param name="start">The starting coordinates (e.g., User Location)</param>
        /// <param name="ziel">The destination coordinates (e.g., Event Location)</param>
        public void RouteAnzeigen(PointLatLng start, PointLatLng ziel)
        {
            // Ensure the route overlay is added to the map instance
            if (!_gmap.Overlays.Contains(_routeOverlay))
            {
                _gmap.Overlays.Add(_routeOverlay);
            }

            // Clear previous routes before drawing a new one
            _routeOverlay.Routes.Clear();

            // Fetch route points using OpenStreetMap provider
            MapRoute route = GMapProviders.OpenStreetMap.GetRoute(start, ziel, false, false, (int)_gmap.Zoom);

            if (route != null)
            {
                GMapRoute r = new GMapRoute(route.Points, "Path to Event");

                // Style the route line (Red color, thickness of 3)
                r.Stroke = new Pen(Color.Red, 3);

                _routeOverlay.Routes.Add(r);

                // Adjust camera to fit the entire route on screen
                _gmap.ZoomAndCenterRoute(r);
            }
            else
            {
                MessageBox.Show("Could not calculate route. Please check your internet connection.", "Routing Error");
            }
        }

        // Shows all events from the database as markers on the map.
        // Each marker stores the EventId in marker.Tag, so clicking works.
        //public void ShowAllEventsOnMap(EventManager eventManager)
        //{
            

        //    if (eventManager == null) throw new ArgumentNullException(nameof(eventManager));

        //    // Load events from DB
        //    var events = eventManager.LoadEvents();
        //    if (events == null) return;

        //    // Remove old markers to avoid duplicates
        //    _markerOverlay.Markers.Clear();

        //    foreach (var ev in events)
        //    {
        //        // Skip invalid coordinates (e.g., 0/0)
        //        if (ev == null) continue;
        //        if (ev.Latitude == 0 && ev.Longitude == 0) continue;

        //        var point = new PointLatLng(ev.Latitude, ev.Longitude);

        //        //  store EventId inside marker.Tag (markerId argument)
        //        CreateMarkerOnMap(point, "red", ev.EventId.ToString(), ev.Title);
        //    }

        //    //  force refresh
        //    _gmap.Refresh();
        //}

        public void CreateColorfulMarkerOnMapDependingOnCategory (PointLatLng coordinates, string? markerId = null)
        {
           string category = _coordinateService.GetCategoryById(markerId) ?? string.Empty;
           if (_colorDependingOnCategoryDict.ContainsKey(category))
            {
                string selectedColor = _colorDependingOnCategoryDict[category];
                CreateMarkerOnMap(coordinates, selectedColor, markerId);
            }
            else
            {
                CreateMarkerOnMap(coordinates, "pink", markerId);
            }

        }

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

