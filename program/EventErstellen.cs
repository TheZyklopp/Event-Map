using GMap.NET;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GMap.NET.Entity.OpenStreetMapGeocodeEntity;
using static System.Resources.ResXFileRef;

namespace Event_Map
{
    
        internal partial class EventErstellen : Form
        {
            private readonly EventManager _eventManager;
            private readonly RegisteredUser _currentUser;

        public EventErstellen(EventManager eventManager, RegisteredUser currentUser)
            {
                InitializeComponent();
                _eventManager = eventManager;
                _currentUser = currentUser;

            // Klick-Events zuweisen
            SpeichernButton.Click += SpeichernButton_Click;

            AbbrechenButton.Click += (s, e) => this.Close();
            }

        private void SpeichernButton_Click(object sender, EventArgs e)
        {
            try
            {

                if (_currentUser == null)
                {
                    MessageBox.Show("Bitte zuerst einloggen!");
                    return;
                }
                //Read user input from form controls
                string title = textBox1.Text;                // Event title
                string description = BeschreibungTextBox.Text;  // Event description
                string category = VeranstaltungComboBox.Text;   // Event category
                string link = "";
                string address = StraßeTextBox.Text;// Optional link (if no input field exists)


                //Combine selected date and selected time into one DateTime value
                DateTime startDateTime = Startdatum.Value.Date +
                                             Startuhrzeit.Value.TimeOfDay;

                //  Convert address string into coordinates
                StringToCoordinateConverter converter = new StringToCoordinateConverter();
                PointLatLng coords = converter.GetCoordinatesFromString(address);

                double latitude = coords.Lat;
                double longitude = coords.Lng;


                // Create a new Event object 
                var ev = new Event
                {
                    Title = title,
                    Description = description,
                    Category = category,
                    Date = startDateTime,
                    Latitude = latitude,
                    Longitude = longitude,
                    Link = "",

                };

                //Save the event using the EventManager
                _eventManager.AddEvent(ev, _currentUser.UserId);

                // Notify the user that the event was saved

                MessageBox.Show("Event wurde gespeichert.", "Erfolg",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                // show Error if something unexpected happens
                    MessageBox.Show("Fehler beim Speichern des Events:\n" + ex.Message,
                        "Fehler",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        private void Startuhrzeit_ValueChanged(object sender, EventArgs e)
        {
            // This method is currently not used.
            // we can add logic here later if you want to react to time changes.
        }

        //private void buttonSpeichern_Click(object sender, EventArgs e)
        //{
        //    // MessageBox.Show(adress.CreateAdressFromTextBoxInput(textBoxAdress.Text, textBoxHouseNumber.Text, textBoxPostalCode.Text)); //test for CreateAdressFromTextBoxInput
        //    string fullAdress = adress.CreateAdressFromTextBoxInputTest(StraßeTextBox.Text, PLZTextBox.Text); //Creates adress String from Textboxinputs
        //    coordinates = converter.GetCoordinatesFromString(fullAdress); //Converts adress String into PointLatLng coordinates
        //    _mapController.CreateMarkerOnMap(coordinates, "red"); // uses Coordinates to create Marker on Map
        //    this.Close(); // closes EventErstellen window
        //}

    }
}
