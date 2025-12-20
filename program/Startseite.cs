using GMap.NET;
using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Event_Map
{
    public partial class Startseite : Form
    {
        MapController mapController = new MapController();

        private EventManager _eventManager;

        private RegisteredUser _currentUser;


        private ToolStripDropDown _datumDropDown;
        private MonthCalendar _datumCalendar;
        private ToolStripItem _lastDatumFilterItem;

        StringToCoordinateConverter converter = new StringToCoordinateConverter();
        Adress adress = new Adress();
        EventCoordinateService eventCoordinateService = new EventCoordinateService();
        EventMapDisplay eventMapDisplay = new EventMapDisplay();
        private Event _selectedEvent;

        public Startseite()
        {
            InitializeComponent();
            IntializeDatumKalenderDropdown();
            // create database manager
            var connectionString =
    "Server=91.65.184.173;Port=3306;Database=eventmapdb;User ID=eventuser;Password=TestPasswort123!;SslMode=None;";
           
            IEventDatabase db = new DatabaseManager();

            // create event manager
            _eventManager = new EventManager(db);

            mapController = new MapController();
            // Initialize permissions for the guest state up on startup
            ApplyRolePermissions();

            EventFilterDropDownButton.DropDown.Closing += EventFilterDropDown_Closing;
        }

        private void ErinnerungButton_Click(object sender, EventArgs e)
        {
            using var dialog = new Erinnerung();
            dialog.ShowDialog(this);
        }

        private void AnmeldenButton_Click(object sender, EventArgs e)
        {

            using var dialog = new Anmelden();

            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.LoggedInUser != null)
            {
                _currentUser = dialog.LoggedInUser;
                ApplyRolePermissions();
                MessageBox.Show("Eingeloggt als: " + _currentUser.Email);
            }
        }

        private void RegistrierenButton_Click(object sender, EventArgs e)
        {
            // Create the registration dialog instance
            using var dialog = new Registrieren();

            // Show the dialog and check the result in a single step
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.NewRegisteredUser != null)
            {
                // Update the current user session with the newly registered user
                this._currentUser = dialog.NewRegisteredUser;

                // Refresh UI to show/hide buttons based on the new user state
                ApplyRolePermissions();

                MessageBox.Show($"Welcome, {_currentUser.Name}! You are now logged in.", "Registration Successful");
            }
        }

        private void InfoButton_Click(object sender, EventArgs e)
        {
            using var dialog = new EventInfo();
            dialog.ShowDialog(this);
        }

        private void InfoEigButton_Click(object sender, EventArgs e)
        {
            // 1) User must be logged in to register for an event
            if (_currentUser == null)
            {
                MessageBox.Show("Bitte zuerst einloggen!");
                return;
            }

            // 2) Get the last clicked marker/event id from the map controller
            string lastId = mapController.GetLastClickedEventId();

            if (string.IsNullOrWhiteSpace(lastId))
            {
                MessageBox.Show("Please click an event marker on the map first.");
                return;
            }

            // 3) Convert marker id to integer EventId (for your own UserEvents table)
            if (!int.TryParse(lastId, out int eventId))
            {
                MessageBox.Show("Selected marker does not contain a valid EventId.");
                return;
            }

            // Example: get some event to show.
            // TODO: replace this with the event that is actually selected in your UI.


            var events = _eventManager.LoadEvents();
            var selectedEvent = _eventManager.GetEventById(eventId);    //events.FirstOrDefault();

            if (selectedEvent == null)
            {
                MessageBox.Show("No event available to show.");
                return;
            }


            using var dialog = new EigEventInfo(_eventManager, _currentUser, selectedEvent);
            dialog.ShowDialog(this);
        }

        private void EventErstellenButton_Click(object sender, EventArgs e)
        {
            using var dialog = new EventErstellen(_eventManager, _currentUser);
            dialog.ShowDialog(this);

            mapController.ShowAllEventsOnMap(_eventManager);

        }

        private void RouteButton_Click(object sender, EventArgs e)
        {

        }

        // Yazan:
        /// <summary>
        /// Controls the visibility and enabled state of UI elements based on the role of the current user.
        /// Called after login, logout, and upon form initialization.
        /// </summary>
        private void ApplyRolePermissions()
        {
            // Check user state
            bool isLoggedIn = _currentUser != null;
            // Check if the user is an Admin (case-insensitive comparison of the role string)
            bool isAdmin = isLoggedIn && _currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

            // 1. Authentication Buttons toggle
            AnmeldenButton.Visible = !isLoggedIn;
            RegistrierenButton.Visible = !isLoggedIn;
            AbmeldenButton.Visible = isLoggedIn;

            // 2. User-specific features (visible only when logged in)
            ErinnerungButton.Visible = isLoggedIn;
            EventErstellenButton.Visible = isLoggedIn;
            InfoEigButton.Visible = isLoggedIn;

            // 3. Admin-specific features
            // These buttons are only visible to users with the "Admin" role.
            UpdateDBButton.Visible = isAdmin;
            UpdateCoordinatesButton.Visible = isAdmin;
            LoeschenButten.Visible = isAdmin;

            // Optional: Update window title to show current status
            this.Text = isLoggedIn
                ? $"Event Map - Logged in as: {_currentUser.Name} ({_currentUser.GetRole()})"
                : "Event Map - Guest";
        }

        private void AbmeldenButton_Click(object sender, EventArgs e)
        {
            // Set user state to logged out
            _currentUser = null;
            // Update the UI to show Login/Register buttons again
            ApplyRolePermissions();
            MessageBox.Show("Successfully logged out.", "Logout", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void Startseite_Load(object sender, EventArgs e)
        {
            mapController.ShowMap(mapPanel); // uses mapPanel as Parent

            mapController.ShowAllEventsOnMap(_eventManager);

            eventMapDisplay.ShowAllEventsOnMap(mapController);

            // Load your created events from Azure SQL
            var events = _eventManager.LoadEvents();

            foreach (var ev in events)
            {
                // Only place markers if coordinates exist
                if (ev.Latitude != 0 && ev.Longitude != 0)
                {
                    // Pass EventId as markerId so we can register for the clicked event later
                    mapController.CreateMarkerOnMap(
                        new PointLatLng(ev.Latitude, ev.Longitude),
                        "blue",
                        ev.EventId.ToString()
                    );
                }
            }
        }

        private async void UpdateDBButton_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateDBButton.Enabled = false;

                var importer = new BerlinEventImporter();
                await importer.UpdateDatabaseFromBerlinAsync();

                var tmImporter = new TicketmasterEventImporter();
                await tmImporter.UpdateDatabaseFromTicketmasterAsync();

                MessageBox.Show("Datenbank aktualisiert.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Aktualisieren:\n" + ex.Message);
            }
            finally
            {
                UpdateDBButton.Enabled = true;
            }
        }

        private void DatumFilter_Click(object sender, EventArgs e)
        {
            _lastDatumFilterItem = sender as ToolStripItem;

            if (_lastDatumFilterItem?.Owner != null)
            {
                var owner = _lastDatumFilterItem.Owner;
                Rectangle itemRec = _lastDatumFilterItem.Bounds;
                Point location = owner.PointToScreen(new Point(itemRec.Left, itemRec.Bottom));

                _datumDropDown.Show(location);
            }
        }

        private void IntializeDatumKalenderDropdown()
        {
            _datumCalendar = new MonthCalendar();
            _datumCalendar.MaxSelectionCount = 1;

            var host = new ToolStripControlHost(_datumCalendar)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false,
                Size = new Size(_datumCalendar.Width + 4, _datumCalendar.Height + 4)
            };

            _datumDropDown = new ToolStripDropDown { Padding = Padding.Empty };
            _datumDropDown.Items.Add(host);

            _datumCalendar.DateSelected += DatumCalendar_DateSelected;
        }

        private void DatumCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime gewähltesDatum = e.Start.Date;

            if (_lastDatumFilterItem != null)
            {
                _lastDatumFilterItem.Text = gewähltesDatum.ToShortDateString();
            }

            _datumDropDown.Close();

            //Filterlogik...
        }


        private void EventFilterDropDownButton_Click(object sender, EventArgs e)
        {

        }

        private void EventFilterDropDown_Closing(object? sender, ToolStripDropDownClosingEventArgs e)
        {
            if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
            {
                e.Cancel = true;
            }
        }

        private void UpdateCoordinatesButton_Click(object sender, EventArgs e)
        {
            eventCoordinateService.UpdateCoordinatesForAllEvents();

        }

        private void KonzertMenuItem_Click(object sender, EventArgs e)
        {

        }



        /// <summary>
        /// Retrieves the ID of the event/marker that was last clicked on the map via the MapController.
        /// </summary>
        /// <returns>The ID (string) of the selected event, or null if no event is selected.</returns>
        private string GetSelectedEventIdFromMap()
        {
            // Access the state of the MapController instance
            return mapController.GetLastClickedEventId();
        }

        private void LoeschenButten_Click(object sender, EventArgs e)
        {// 1. Get the selected event ID from the map controller
            string eventIdString = GetSelectedEventIdFromMap();

            if (string.IsNullOrWhiteSpace(eventIdString))
            {
                MessageBox.Show("Bitte wählen Sie zuerst einen Marker auf der Karte aus, den Sie löschen möchten.", "Auswahl fehlt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Try to parse the ID to an integer (as DeleteEvent expects an int)
            if (!int.TryParse(eventIdString, out int eventIdToDelete))
            {
                MessageBox.Show("Die Event-ID ist ungültig .", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Securely check the role (redundant, but good practice)
            bool isAdmin = _currentUser != null && _currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin)
            {
                MessageBox.Show("Keine Berechtigung zum Löschen.", "Zugriff verweigert", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 4. Confirmation and Deletion
            if (MessageBox.Show($"Sind Sie sicher, dass Sie Event ID {eventIdToDelete} löschen möchten?",
                                "Event löschen",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // SUCCESS: Call the specific Admin method
                    Admin adminUser = (Admin)_currentUser;
                    adminUser.DeleteEvent(eventIdToDelete);

                    MessageBox.Show($"Event ID {eventIdToDelete} wurde erfolgreich gelöscht.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Wichtig: Die Marker auf der Karte neu laden (TODO: Implement logic to reload events/markers)
                    // eventMapDisplay.ShowAllEventsOnMap(mapController);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Löschfehler: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void buttonStandortAnzeigen_Click(object sender, EventArgs e)
        {
            using var dialog = new Standort(mapController);
            dialog.ShowDialog(this);
           

        }

        
    }
}
