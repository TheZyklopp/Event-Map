namespace Event_Map
{
    public partial class Startseite : Form
    {
        MapController mapController = new MapController();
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
            using var dialog = new EventErstellen();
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
            mapController.ShowMap(mapPanel);
        }

        private async void UpdateDBButton_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateDBButton.Enabled = false;

                var importer = new BerlinEventImporter();
                await importer.UpdateDatabaseFromBerlinAsync();

                var tmImporter = new TicketmasterEventImporter();
                await tmImporter.UpdateDatabaseFromTicketmasterAsync();

                MessageBox.Show("Datenbank aktualisiert.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Aktualisieren:\n" + ex.Message);
            }
            finally
            {
                UpdateDBButton.Enabled = true;
            }
        }
    }
}
