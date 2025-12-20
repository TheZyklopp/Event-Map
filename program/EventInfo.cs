using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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

        
        private Event _selectedEvent;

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
        //public EventInfo(string idOrOriginalId) : this()
        //{
        //    // MessageBox.Show($"EventInfo ctor called with id={idOrOriginalId}", "DEBUG"); //Problem Test
        //    _idOrOrginalId = idOrOriginalId;
        //}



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

            string sqlBerlinEvents = @"
                    SELECT Name, Category, Street, ZipCode, StartDateTime, EndDateTime, TimeInfoRaw, Url
                    FROM Events
                    WHERE (OriginalId = @OriginalId) OR (Id = @Id)
                    ORDER BY (OriginalID = @OriginalId) DESC, (Id = @Id) DESC, StartDateTime DESC
                    LIMIT 1;";


            const string sqlTicketmaster = @"
                SELECT Name, Category, Street, ZipCode, StartDateTime, EndDateTime, TimeInfoRaw, Url, Id, OriginalId, Source
                FROM Events
                WHERE Source = 'Ticketmaster' AND ((OriginalId = @OriginalId) OR (Id = @Id))
                ORDER BY (OriginalId = @OriginalId) DESC, (Id = @Id) DESC, StartDateTime DESC
                LIMIT 1;";

            await using var conn = new MySqlConnection(ConnectionString);
            await conn.OpenAsync();

            // Local formatter: converts a data record to a readable text block. This function is pure formatting logic and intentionally uses IDataRecord so it can operate on different reader implementations.
            static string FormatFromReader(IDataRecord reader, out string www)
            {
                // Read simple textual columns, handling DBNull.
                string bezeichnung = reader["Name"] is DBNull ? "" : reader["Name"].ToString() ?? "";
                string kategorie = reader["Category"] is DBNull ? "" : reader["Category"].ToString() ?? "";
                string strasse = reader["Street"] is DBNull ? "" : reader["Street"].ToString() ?? "";
                string plz = reader["ZipCode"] is DBNull ? "" : reader["ZipCode"].ToString() ?? "";
                string zeit = reader["TimeInfoRaw"] is DBNull ? "" : reader["TimeInfoRaw"].ToString() ?? "";

                // Save WWW link for later sharing
                www = reader["Url"] is DBNull ? "" : reader["Url"].ToString() ?? "";

                // Attempt to read date/time columns safely; columns may be missing or null.
                DateTime? vonDT = null;
                DateTime? bisDT = null;


                try
                {
                    int idxVon = reader.GetOrdinal("StartDateTime");
                    if (!reader.IsDBNull(idxVon))
                    {
                        vonDT = reader.GetDateTime(idxVon);
                    }
                }
                catch (IndexOutOfRangeException) { }

                try
                {
                    int idxBis = reader.GetOrdinal("EndDateTime");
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


            async Task<string?> TryQueryAndFormatAsync(string sql, Action<MySqlCommand> addParams)
            {
                await using var cmd = new MySqlCommand(sql, conn);
                addParams?.Invoke(cmd);
                await using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var text = FormatFromReader(reader, out var link);
                    _eventLink = link;
                    return text;
                }
                return null;
            }



            if (!string.IsNullOrWhiteSpace(idOrOrginalId) && idOrOrginalId.StartsWith("TM", StringComparison.OrdinalIgnoreCase))
            {
                var resTm = await TryQueryAndFormatAsync(sqlTicketmaster, cmd =>
                {
                    cmd.Parameters.AddWithValue("@OriginalId", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Id", idOrOrginalId);
                });
                return resTm ?? $"Kein Eintrag gefunden für '{idOrOrginalId}'.";
            }


            if (isNumeric)
            {
                var resTm = await TryQueryAndFormatAsync(sqlTicketmaster, cmd =>
                {
                    // Falls OriginalId-Spalte in Events varchar ist, MySqlConnector erledigt Konvertierung; ansonsten passe an.
                    cmd.Parameters.AddWithValue("@OriginalId", originalId);
                    cmd.Parameters.AddWithValue("@Id", idOrOrginalId);
                });
                if (resTm is not null) return resTm;

                var resBerlin = await TryQueryAndFormatAsync(sqlBerlinEvents, cmd =>
                {
                    cmd.Parameters.AddWithValue("@OriginalId", originalId);
                    cmd.Parameters.AddWithValue("@Id", idOrOrginalId);
                });
                if (resBerlin is not null) return resBerlin;

                return $"Kein Eintrag gefunden für '{idOrOrginalId}'.";
            }


            var resBerlinById = await TryQueryAndFormatAsync(sqlBerlinEvents, cmd =>
            {
                cmd.Parameters.AddWithValue("@OriginalId", DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", idOrOrginalId);
            });
            if (resBerlinById is not null) return resBerlinById;

            var resTmById = await TryQueryAndFormatAsync(sqlTicketmaster, cmd =>
            {
                cmd.Parameters.AddWithValue("@OriginalId", DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", idOrOrginalId);
            });
            if (resTmById is not null) return resTmById;



            return $"Kein Eintrag gefunden für '{idOrOrginalId}'.";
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




        private IUser? _currentUser;


        internal EventInfo(string eventId, IUser user) : this()
        {
            this._idOrOrginalId = eventId;
            this._currentUser = user;


        }




        private void Loeschen_Click(object sender, EventArgs e)
        {
            // 1. Check if a user is logged in at all
            if (_currentUser == null)
            {
                MessageBox.Show("Please log in to perform this action.", "Not Logged In",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Check if the logged-in user has the "Admin" role
            if (!string.Equals(_currentUser.GetRole(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Access denied: You are not an Admin.", "Permission Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Confirm deletion
            var result = MessageBox.Show("Are you sure you want to delete this event?", "Confirm Deletion",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Try to convert the string ID to an int
                if (int.TryParse(_idOrOrginalId, out int numericId))
                {
                    // Check if the object is an Admin and call the method with the int
                    if (_currentUser is Admin adminUser)
                    {
                        try
                        {
                            // Call the method using the converted integer
                            adminUser.DeleteEvent(numericId);

                            MessageBox.Show("Event deleted successfully.", "Success");

                            // Set DialogResult to OK to trigger a refresh on the main map
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error during deletion: {ex.Message}", "Database Error");
                        }
                    }
                }
                else
                {
                    // This happens if the ID is a Ticketmaster ID (e.g., starts with "TM") 
                    // and your int-based DeleteEvent can't handle strings.
                    MessageBox.Show("This event has a non-numeric ID and cannot be deleted using this method.",
                                    "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }



}
