using GMap.NET;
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
    public partial class EventErstellen : Form
    {
        private MapController _mapController;
        Adress adress = new Adress();
        StringToCoordinateConverter converter = new StringToCoordinateConverter();
        PointLatLng coordinates = new PointLatLng();


     
        internal EventErstellen(MapController mapcontroller) // uses mapController from StartSeite
        {
            InitializeComponent();
            _mapController = mapcontroller;
        }

        private void buttonSpeichern_Click(object sender, EventArgs e)
        {
            // MessageBox.Show(adress.CreateAdressFromTextBoxInput(textBoxAdress.Text, textBoxHouseNumber.Text, textBoxPostalCode.Text)); //test for CreateAdressFromTextBoxInput

        }

        private void CreateCoordinatesButton_Click(object sender, EventArgs e)
        {
            string fullAdress = adress.CreateAdressFromTextBoxInput(textBoxAdress.Text, textBoxHouseNumber.Text, textBoxPostalCode.Text); //Creates adress String from Textboxinputs
            coordinates = converter.GetCoordinatesFromAddress(fullAdress); //Converts adress String into PointLatLng coordinates
            _mapController.CreateMarkerOnMap(coordinates, "red"); // uses Coordinates to create Marker on Map
        }
    }
}
