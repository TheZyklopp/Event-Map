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
    internal partial class EigEventInfo : Form
    {
        private readonly EventManager _eventManager;
        private readonly RegisteredUser _currentUser;
        private readonly Event _currentEvent;
        public EigEventInfo(EventManager eventManager, RegisteredUser currentUser, Event currentEvent)
        {
            InitializeComponent();
            _eventManager = eventManager;
            _currentUser = currentUser;
            _currentEvent = currentEvent;

            InfoTextBox.Text = _currentEvent.Description;

        }


        private void SchliessenButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InfoTextBox_TextChanged(object sender, EventArgs e)
        {
            InfoTextBox.ReadOnly = true;
        }

        private void AnmeldenButton_Click(object sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Bitte zuerst einloggen!");
                return;
            }

            bool success = _eventManager.SaveUserEvent(_currentUser, _currentEvent);

            if (!success)
                MessageBox.Show("Du bist bereits für dieses Event angemeldet.");
            else
                MessageBox.Show("Erfolgreich für das Event angemeldet!");

        }
    }
}
