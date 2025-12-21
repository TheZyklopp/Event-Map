using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Event_Map
{
    internal partial class Standort : Form
    {
        private readonly MapController _mapController;
        UserLocationService _userLocationService = new UserLocationService();

        public Standort(MapController mapController)
        {
            InitializeComponent();
            this._mapController = mapController;
        }

        private void buttonStandortSpeichern_Click(object sender, EventArgs e)
        {
            _mapController.DeleteMarkerByMarkerTag("Ihr Standort");

            // Convert text input to coordinates
            string fullAddress = $"{textBoxStraße.Text} {textBoxHausnummer.Text}, {textBoxPostleitzahl.Text}";

            // We use the Geocoder to get the PointLatLng
            var pos = GMap.NET.MapProviders.GMapProviders.OpenStreetMap.GetPoint(fullAddress, out var status);

            if (status == GMap.NET.GeoCoderStatusCode.OK && pos != null)
            {
                // Save the coordinates in the controller for the route button!
                _mapController.UserHomeLocation = pos;

                // Show marker on map
                _mapController.CreateMarkerOnMap(pos.Value, "bluedot", "Ihr Standort");

                MessageBox.Show("Location saved successfully!", "Success");
                this.Close();
            }
            else
            {
                MessageBox.Show("Address not found. Please check your input.", "Error");
            }
        }

    }
}
