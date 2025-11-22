using GMap.NET;

namespace Event_Map
{
    public partial class Startseite : Form
    {
        MapController mapController = new MapController();
        StringToCoordinateConverter converter = new StringToCoordinateConverter();
        Adress adress = new Adress();
        public Startseite()
        {
            InitializeComponent();
        }

        private void ErinnerungButton_Click(object sender, EventArgs e)
        {
            using var dialog = new Erinnerung();
            dialog.ShowDialog(this);
        }

        private void AnmeldenButton_Click(object sender, EventArgs e)
        {
            using var dialog = new Anmelden();
            dialog.ShowDialog(this);
        }

        private void RegistrierenButton_Click(object sender, EventArgs e)
        {
            using var dialog = new Registrieren();
            dialog.ShowDialog(this);
        }

        private void InfoButton_Click(object sender, EventArgs e)
        {
            using var dialog = new EventInfo();
            dialog.ShowDialog(this);
        }

        private void InfoEigButton_Click(object sender, EventArgs e)
        {
            using var dialog = new EigEventInfo();
            dialog.ShowDialog(this);
        }

        private void EventErstellenButton_Click(object sender, EventArgs e)
        {
            using var dialog = new EventErstellen(mapController); // mapController is handed over to EventErstellen, so they use same instance of MapController
            dialog.ShowDialog(this);
        }

        private void RouteButton_Click(object sender, EventArgs e)
        {

        }

        private void AbmeldenButton_Click(object sender, EventArgs e)
        {

        }

        private void Startseite_Load(object sender, EventArgs e)
        {
            mapController.ShowMap(mapPanel); // uses mapPanel as Parent
           
        }

    
      
    }
}
