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

namespace Event_Map
{
    
        internal partial class EventErstellen : Form
        {
            private readonly EventManager _eventManager;

            internal EventErstellen(EventManager eventManager)
            {
                InitializeComponent();
                _eventManager = eventManager;

                // Klick-Events zuweisen
                SpeichernButton.Click += SpeichernButton_Click;
                AbbrechenButton.Click += (s, e) => this.Close();
            }

            private void SpeichernButton_Click(object sender, EventArgs e)
            {
                try
                {
                //Read user input from form controls
                    string title = textBox1.Text;                // Name der Veranstaltung
                    string description = BeschreibungTextBox.Text;  // Beschreibung
                    string category = VeranstaltungComboBox.Text;   // Art der Veranstaltung
                                                                    // TeilnehmerZahlComboBox könnt ihr später noch auswerten

                //Combine selected date and selected time into one DateTime value
                DateTime startDateTime = Startdatum.Value.Date +
                                             Startuhrzeit.Value.TimeOfDay;

                // No real geodata yet
                    double latitude = 0.0;
                    double longitude = 0.0;

                // Create a new Event object 
                    var ev = new Event
                    {
                        Title = title,
                        Description = description,
                        Category = category,
                        Date = startDateTime,
                        Latitude = latitude,
                        Longitude = longitude,
                        
                    };

                //Save the event using the EventManager
                    _eventManager.AddEvent(ev);
               
                // Notify the user that the event was saved

                    MessageBox.Show("Event wurde gespeichert.", "Erfolg",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                }
                catch (Exception ex)
                {
                // Error popup if something unexpected happens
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

    }
}
