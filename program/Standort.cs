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
            _userLocationService.ShowUserLocationOnMapByTextInput(_mapController, textBoxStraße.Text, textBoxHausnummer.Text, textBoxPostleitzahl.Text);
            this.Close();
        }

    }
}
