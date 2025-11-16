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
    public partial class EventInfo : Form
    {
        public EventInfo()
        {
            InitializeComponent();
        }

        private void EventInfoTextBox_TextChanged(object sender, EventArgs e)
        {
            EventInfoTextBox.ReadOnly = true; 
        }
    }
}
