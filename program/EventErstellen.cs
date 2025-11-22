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
        MapController mapController = new MapController();
        Adress adress = new Adress();

        public EventErstellen()
        {
            InitializeComponent();
        }

        private void buttonSpeichern_Click(object sender, EventArgs e)
        {
            // MessageBox.Show(adress.CreateAdressFromTextBoxInput(textBoxAdress.Text, textBoxHouseNumber.Text, textBoxPostalCode.Text)); //test for CreateAdressFromTextBoxInput

        }

    }
}
