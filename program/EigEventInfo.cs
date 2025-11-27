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
    public partial class EigEventInfo : Form
    {
        public EigEventInfo()
        {
            InitializeComponent();
        }


        private void SchliessenButton_Click(object sender, EventArgs e)
        {

        }

        private void InfoTextBox_TextChanged(object sender, EventArgs e)
        {
            InfoTextBox.ReadOnly = true; 
        }
    }
}
