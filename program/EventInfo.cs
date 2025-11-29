using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Event_Map
{
    public partial class EventInfo : Form
    {

        private readonly BerlinEventImporter _provider;
        private readonly string? _idOrOrginalId;
        private string? _eventLink;

        private const string ConnectionString = "Server=eventmap-sqlserver.database.windows.net;Database=eventmapdb;User Id=sqladmin;Password=XvME253g00C5;Encrypt=True;";

        private const string TestId = "SF109";      //Test

        public EventInfo()
        {
            InitializeComponent();

            _provider = new BerlinEventImporter();
            this.Load += EventInfo_Load;
        }


        public EventInfo(string idOrOriginalId) : this()
        {
            _idOrOrginalId = idOrOriginalId;
        }



        private async void EventInfo_Load(object? sender, EventArgs e)
        {

            //Test
            var idToUse = string.IsNullOrWhiteSpace(_idOrOrginalId) ? TestId : _idOrOrginalId;
            if (string.IsNullOrWhiteSpace(idToUse))
            {
                EventInfoTextBox.Text = "Test fehlgeschlagen";
                return;
            }
            if (string.IsNullOrWhiteSpace(_idOrOrginalId))
            {
                EventInfoTextBox.Text = $"{TestId}";
            }
            //Test


           /* if (string.IsNullOrWhiteSpace(_idOrOrginalId))
            {
                EventInfoTextBox.Text = "Keine Event Id übergeben.";
                return;
            }   */

            EventInfoTextBox.Text = "Event Infos laden...";

            try
            {
                var text = await LoadSingleEventSummaryAsync(idToUse); //eig. _idOrOrginalId
                EventInfoTextBox.Text = text;
            }
            catch (Exception ex)
            {
                EventInfoTextBox.Text = $"Fehler beim laden des Events: {ex.Message}";
            }
        }


        private async Task<string> LoadSingleEventSummaryAsync(string idOrOrginalId)
        {
            bool isNumeric = int.TryParse(idOrOrginalId, System.Globalization.NumberStyles.Integer, CultureInfo.InvariantCulture, out int originalId);

            string sqlByOriginal = @"
                SELECT TOP 1 Bezeichnung, Kategorie, Strasse, PLZ, Von, Bis, Zeit, WWW
                FROM BerlinEvents
                WHERE OriginalId = @OriginalId
                ORDER BY Von DESC, OriginalId DESC;";

            string sqlById = @"
                SELECT TOP 1 Bezeichnung, Kategorie, Strasse, PLZ, Von, Bis, Zeit, WWW
                FROM BerlinEvents
                WHERE Id = @Id
                ORDER BY Von DESC;";

            using var conn = new SqlConnection(ConnectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(isNumeric ? sqlByOriginal : sqlById, conn);

            if (isNumeric)
            {
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = originalId});
            }
            else
            {
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.NVarChar, 100) { Value =(object) idOrOrginalId ?? DBNull.Value});
            }

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return $"Kein Eintrag gefunden für '{idOrOrginalId}'.";
            }

            string bezeichnung = reader["Bezeichnung"] is DBNull ? "" : reader["Bezeichnung"].ToString() ?? "";
            string kategorie = reader["Kategorie"] is DBNull ? "" : reader["Kategorie"].ToString() ?? "";
            string strasse = reader["Strasse"] is DBNull ? "" : reader["Strasse"].ToString() ?? "";
            string plz = reader["PLZ"] is DBNull ? "" : reader["PLZ"].ToString() ?? "";
            string zeit = reader["Zeit"] is DBNull ? "" : reader["Zeit"].ToString() ?? "";

            _eventLink = reader["WWW"] is DBNull? "" : reader["WWW"].ToString() ?? "";

            DateTime? vonDT = null;
            DateTime? bisDT = null;

            int idxVon = reader.GetOrdinal("Von");
            if (!reader.IsDBNull(idxVon))
            {
                vonDT = reader.GetFieldValue<DateTime>(idxVon);
            }

            int idxBis = reader.GetOrdinal("Bis");
            if (!reader.IsDBNull(idxBis))
            {
                bisDT = reader.GetFieldValue<DateTime>(idxBis);
            }

            var sb = new StringBuilder();

            sb.AppendLine(!string.IsNullOrWhiteSpace(bezeichnung) ? bezeichnung : "(keine Bezeichnung)");
            sb.AppendLine();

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

        private static bool HasColumn(IDataRecord reader, string columnName)
        {
            try
            {
                return reader.GetOrdinal(columnName) >= 0;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
        }

        private void EventInfoTextBox_TextChanged(object sender, EventArgs e)
        {
            EventInfoTextBox.ReadOnly = true;


        }

        private void SchließenButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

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
