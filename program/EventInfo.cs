using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;  // <- MUSS RAUS! Danach alle angaben mit SQL ändern zu MYSQL
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;


namespace Event_Map
{
    public partial class EventInfo : Form
    {

        private readonly BerlinEventImporter _provider;
        private readonly string? _idOrOrginalId;
        private string? _eventLink;

        private const string ConnectionString = "Server=91.65.184.173;Port=3306;Database=eventmapdb;User ID=eventuser;Password=TestPasswort123!;SslMode=None;";

       // private const string TestId = "SF109";      //Test       TestID: TMZ698xZC2Z16vPZoO16 , 

        public EventInfo()
        {
            InitializeComponent();

            _provider = new BerlinEventImporter();
            // Register load handler (actual data loading happens there)
            this.Load += EventInfo_Load;
        }


        // Create form for a specific event id or original id.
        public EventInfo(string idOrOriginalId) : this()
        {
           // MessageBox.Show($"EventInfo ctor called with id={idOrOriginalId}", "DEBUG"); //Problem Test
            _idOrOrginalId = idOrOriginalId;
        }



        private async void EventInfo_Load(object? sender, EventArgs e)
        {

            //Test
           /* var idToUse = string.IsNullOrWhiteSpace(_idOrOrginalId) ? TestId : _idOrOrginalId;
            if (string.IsNullOrWhiteSpace(idToUse))
            {
                EventInfoTextBox.Text = "Test fehlgeschlagen";
                return;
            }
            if (string.IsNullOrWhiteSpace(_idOrOrginalId))
            {
                EventInfoTextBox.Text = $"{TestId}";
            } */
            //Test


             if (string.IsNullOrWhiteSpace(_idOrOrginalId))
            {
                EventInfoTextBox.Text = "Keine Event Id übergeben.";
                return;
            }   

            EventInfoTextBox.Text = "Event Infos laden...";

            try
            {
                // Load and format the event information text
                var text = await LoadSingleEventSummaryAsync(_idOrOrginalId); //Test: idToUse       _idOrOrginalId
                EventInfoTextBox.Text = text;
            }
            catch (Exception ex)
            {
                EventInfoTextBox.Text = $"Fehler beim laden des Events: {ex.Message}";
            }
        }


        // Loads a single event (by Id or OriginalId) and returns a formatted text summary.
         private async Task<string> LoadSingleEventSummaryAsync(string idOrOrginalId)
        {
            // Check whether the given id is numeric → then treat it as OriginalId
            bool isNumeric = int.TryParse(idOrOrginalId, NumberStyles.Integer, CultureInfo.InvariantCulture, out int originalId);

            // Query when searching by OriginalId in Events (numeric) from BerlinEvent
            string sqlBerlinByOriginal = @"
                SELECT TOP 1 Bezeichnung, Kategorie, Strasse, PLZ, Von, Bis, Zeit, WWW
                FROM BerlinEvents
                WHERE OriginalId = @OriginalId
                ORDER BY Von DESC, OriginalId DESC;";

            // Query when searching by Id in Events (string like "SF109")
            string sqlBerlinById = @"
                SELECT TOP 1 Bezeichnung, Kategorie, Strasse, PLZ, Von, Bis, Zeit, WWW
                FROM BerlinEvents
                WHERE Id = @Id
                ORDER BY Von DESC;";

            // Query when searching by OriginalId in Events (numeric) from Ticketmaster
            string sqlTicketmasterByOriginal = @"
                SELECT TOP 1 Name AS Bezeichnung,
                             Category AS Kategorie,
                             Street AS Strasse,
                             ZipCode AS PLZ,
                             StartDateTime AS Von,
                             EndDateTime AS BIs,
                             TimeInfoRaw AS Zeit,
                             URL AS WWW
                FROM Events
                WHERE OriginalID = @ OriginalId AND Source = 'Ticketmaster'
                ORDER BY StartDateTime DESC, OriginalId DESC;";

            // Query when searching by Id in Events (string like "TMZ698xZC2Z16ee77KoY")
            string sqlTicketmasterById = @"
                SELECT TOP 1 Name AS Bezeichnung,
                             Category AS Kategorie,
                             Street AS Strasse,
                             ZipCode AS PLZ,
                             StartDateTime AS Von,
                             EndDateTime AS Bis,
                             TimeInfoRaw AS Zeit,
                             Url AS WWW
                FROM Events
                WHERE Id = @Id AND Source = 'Ticketmaster'
                ORDER BY StartDateTime DESC;";

            using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            // Local formatter: converts a data record to a readable text block. This function is pure formatting logic and intentionally uses IDataRecord so it can operate on different reader implementations.
            static string FormatFromReader(IDataRecord reader, out string www)
            {
                // Read simple textual columns, handling DBNull.
                string bezeichnung = reader["Bezeichnung"] is DBNull ? "" : reader["Bezeichnung"].ToString() ?? "";
                string kategorie = reader["Kategorie"] is DBNull ? "" : reader["Kategorie"].ToString() ?? "";
                string strasse = reader["Strasse"] is DBNull ? "" : reader["Strasse"].ToString() ?? "";
                string plz = reader["PLZ"] is DBNull ? "" : reader["PLZ"].ToString() ?? "";
                string zeit = reader["Zeit"] is DBNull ? "" : reader["Zeit"].ToString() ?? "";

                // Save WWW link for later sharing
                www = reader["WWW"] is DBNull ? "" : reader["WWW"].ToString() ?? "";

                // Attempt to read date/time columns safely; columns may be missing or null.
                DateTime? vonDT = null;
                DateTime? bisDT = null;

                //Date
                try
                {
                    int idxVon = reader.GetOrdinal("Von");
                    if (!reader.IsDBNull(idxVon))
                    {
                        vonDT = reader.GetDateTime(idxVon);
                    }
                }
                catch (IndexOutOfRangeException) { }

                try
                {
                    int idxBis = reader.GetOrdinal("Bis");
                    if (!reader.IsDBNull(idxBis))
                    {
                        bisDT = reader.GetDateTime(idxBis);
                    }
                }
                catch (IndexOutOfRangeException) { }

                var sb = new StringBuilder();
                sb.AppendLine(!string.IsNullOrWhiteSpace(bezeichnung) ? bezeichnung : "(keine Bezeichnung)");

                if (!string.IsNullOrWhiteSpace(kategorie))
                {
                    sb.AppendLine(kategorie);
                }

                var adresseParts = new List<string>();
                if (!string.IsNullOrWhiteSpace(strasse))
                {
                    adresseParts.Add(strasse);
                }
                if (!string.IsNullOrWhiteSpace(plz))
                {
                    adresseParts.Add(plz);
                }
                if (adresseParts.Count > 0)
                {
                    sb.AppendLine(string.Join(", ", adresseParts));
                }

                if (vonDT.HasValue || bisDT.HasValue)
                {
                    string vonStr = vonDT?.ToString("dd.MM.yyyy") ?? "";
                    string bisStr = bisDT?.ToString("dd.MM.yyyy") ?? "";

                    if (!string.IsNullOrEmpty(vonStr) && !string.IsNullOrEmpty(bisStr))
                    {
                        sb.AppendLine($"{vonStr} - {bisStr}");
                    }
                    else if (!string.IsNullOrEmpty(vonStr))
                    {
                        sb.AppendLine(vonStr);
                    }
                    else
                    {
                        sb.AppendLine(bisStr);
                    }
                }

                if (!string.IsNullOrWhiteSpace(zeit))
                {
                    sb.AppendLine($"Uhrzeit: {zeit}");
                }

                return sb.ToString();
            }


                // 1) If id starts with "TM" treat as Ticketmaster id and query Events by Id.
                if (!string.IsNullOrWhiteSpace(idOrOrginalId) && idOrOrginalId.StartsWith("TM", StringComparison.OrdinalIgnoreCase))
                {
                    using var cmd = new SqlCommand(sqlTicketmasterById, conn);
                    {
                        cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.NVarChar, 100) { Value = idOrOrginalId });

                        using var reader = await cmd.ExecuteReaderAsync();
                        if (await reader.ReadAsync())
                        {
                            // Format result and cache WWW link for "Teilen" button
                            var text = FormatFromReader(reader, out var link);
                            _eventLink = link;
                            return text;
                        }
                    }
                }

                // 2) If the id is numeric, first try Ticketmaster by OriginalId , then fallback to BerlinEvents where OriginalId is stored as INT.
                if (isNumeric)
                {
                    using(var cmd = new SqlCommand(sqlTicketmasterByOriginal, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@OriginalId", SqlDbType.NVarChar, 100) { Value = originalId.ToString(CultureInfo.InvariantCulture) });
                        using var reader = await cmd.ExecuteReaderAsync();
                        if (await reader.ReadAsync())
                        {
                            var text = FormatFromReader(reader, out var link);
                            return text;
                        }
                    }

                    using(var cmd2 = new SqlCommand(sqlBerlinByOriginal, conn))
                    {
                        cmd2.Parameters.Add(new SqlParameter("@OriginalId", SqlDbType.Int) { Value = originalId });
                        using var reader = await cmd2.ExecuteReaderAsync();
                        if(await reader.ReadAsync())
                        {
                            var text = FormatFromReader(reader, out var link);
                            _eventLink = link;
                            return text;
                        }
                    }
                }

                // 3) Non-numeric id (e.g. SF109) - try BerlinEvents by Id first
                using (var cmdBerlin = new SqlCommand(sqlBerlinById, conn))
                {
                    cmdBerlin.Parameters.Add(new SqlParameter("@Id", SqlDbType.NVarChar, 100) { Value = (object)idOrOrginalId ?? DBNull.Value });
                    using var readerBerlin = await cmdBerlin.ExecuteReaderAsync();
                    if(await readerBerlin.ReadAsync())
                    {
                        var text = FormatFromReader(readerBerlin, out var link);
                        _eventLink = link;
                        return text;
                    }
                }

                // Last attempt: query Events by Id.
                using (var cmdEvents = new SqlCommand(sqlTicketmasterById, conn))
                {
                    cmdEvents.Parameters.Add(new SqlParameter("@Id", SqlDbType.NVarChar, 100) { Value = (object)idOrOrginalId ?? DBNull.Value});
                    using var readerEvents = await cmdEvents.ExecuteReaderAsync();
                    if( await readerEvents.ReadAsync())
                    {
                        var text = FormatFromReader(readerEvents, out var link);
                        _eventLink = link;
                        return text;
                    }
                }

                return $"Kein Eintrag gefunden für '{idOrOrginalId}'";
            
         }

        

        private void EventInfoTextBox_TextChanged(object sender, EventArgs e)
        {
            EventInfoTextBox.ReadOnly = true;


        }

        private void SchließenButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // "Teilen" button: copy event link to clipboard (if present)
        private void TeilenButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_eventLink))
            {
                MessageBox.Show("Kein Link vorhanden.", "Teilen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Clipboard.SetText(_eventLink);
                MessageBox.Show("Link in die Zwischenablage kopiert", "Teilen", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            { 
            MessageBox.Show($"Fehler beim kopieren in die Zwischenablage: {ex.Message}", "Teilen", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }



}
