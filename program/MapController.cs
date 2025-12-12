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

        //Field to store the ID of the last clicked event/marker
        private string _lastClickedEventId = null;

        // Public method to retrieve the last clicked ID for external components (like Startseite)
        public string GetLastClickedEventId()
        {
            return _lastClickedEventId;
        }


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
            gmap.MinZoom = 1; //min Zoom if you set higher you cannot zoom out as far
            gmap.MaxZoom = 20; //max Zoom if set higher you can zoom closer
            gmap.Zoom = 11; // default Zoom Settings

            //using Berlin Coordinates as a starting position on the map (https://www.mapcoordinates.net/)
            gmap.Position = new PointLatLng(52.518847, 13.408105);

            //Map draging functions (allows draging)
            gmap.DragButton = MouseButtons.Left; //sets left mouse buttons to be able to drag the map

            gmap.ShowCenter = false;

            gmap.OnMarkerClick -= Gmap_OnMarkerClick;
            gmap.OnMarkerClick += Gmap_OnMarkerClick;

            // CreateMarkerOnMap
            //markerOverlay = new GMapOverlay("markerOverlay"); // creates new GMapOverlay for markers
            gmap.Overlays.Add(overlayForMarkers); // adds overlay for markers to gmap
        }

        //ChatGPT Prompt: "wie setzt man in gmap ein marker auf einer karte"
        public void CreateMarkerOnMap (PointLatLng coordinates, string markerColor, string? markerId = null)
        {
            GMarkerGoogleType selectedColor = GMarkerGoogleType.red; // red is default color, if the string is not a key of the Dictionary

            // if the entered string for markerColor is a key of the markerColorDictionary, use the value of the Dictionary for selectedColor
            if (markerColorDict.ContainsKey(markerColor))
            {
                selectedColor = markerColorDict[markerColor];
            }

            GMarkerGoogle marker = new GMarkerGoogle (coordinates, selectedColor); //defines marker pos. and color

            if (!string.IsNullOrWhiteSpace(markerId))
            {
                marker.Tag = markerId;
                marker.ToolTipText = markerId;
                marker.ToolTipMode = MarkerTooltipMode.OnMouseOver;
            }

            overlayForMarkers.Markers.Add(marker);// adds marker to overlay
            //gmap.Position = coordinates; // camera jumps to new created point

        }

        private void Gmap_OnMarkerClick(GMapMarker item, MouseEventArgs e)
        {
            if (item == null)
            {
                return;
            }

            // Try to read the event ID stored in the marker's Tag property
            var id = item.Tag as string;

            // If no ID is stored, attempt to resolve it by matching coordinates
            if (string.IsNullOrWhiteSpace(id))
            {
                try
                {
                    // Load all event IDs with their coordinates from the database
                    var esc = new EventCoordinateService();
                    var events = esc.GetAllEventIdsWithCoordinates();

                    if (events != null && events.Count > 0)
                    {
                        // Build a dictionary for fast lookup by coordinate key
                        var lookup = new Dictionary<string, string>(StringComparer.Ordinal);
                        foreach (var ev in events)
                        {
                            lookup[CoordinateKey(ev.Coordinates)] = ev.Id;
                        }

                        // Create a key for the clicked marker's coordinates
                        var key = CoordinateKey(item.Position);

                        // Try to find a matching event ID using the coordinate lookup
                        if (lookup.TryGetValue(key, out var foundId))
                        {
                            id = foundId;
                            // Cache the resolved ID inside the marker
                            item.Tag = id;

                            // If the marker is a Google marker, update its tooltip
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
                }
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Keine ID bei diesem Marker vorhanden.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Store the resolved ID internally for external access
            this._lastClickedEventId = id;

            try
            {
                // Open the detailed EventInfo dialog for the found ID
                using var info = new EventInfo(id);
                info.ShowDialog();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Fehler beim Öffnen der Event-Info: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        // Generates a string key from latitude/longitude with fixed formatting for dictionary lookup
        private static string CoordinateKey(PointLatLng p) => $"{p.Lat:F6}|{p.Lng:F6}";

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

