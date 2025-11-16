using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Event_Map;


namespace Event_Map
{
    public class BerlinEventImporter
    {
        private readonly string _connectionString;

        public BerlinEventImporter(string connectionString)
        {
            _connectionString = connectionString;
        }

        // öffentliches API: das rufst du vom Button aus
        public async Task UpdateDatabaseFromBerlinAsync()
        {
            var url = "https://www.berlin.de/sen/web/service/maerkte-feste/strassen-volksfeste/index.php/index/all.csv?q=";
            //erzeugt ein Objekt für HTTP anfragen
            //using entfernt die variable direkt nach der nutzung.
            using var httpClient = new HttpClient();
            //Läd inhalt der CSV als Stream
            using var stream = await httpClient.GetStreamAsync(url);
            //liest den Stream im UTF8 Format
            using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);

            //NuGet CsvHelper 
            var config = new CsvConfiguration(CultureInfo.GetCultureInfo("de-DE"))
            {
                //spalten mit ; getrennt
                Delimiter = ";",
                //erste Zeile ist Kopfzeile
                HasHeaderRecord = true
            };


            using var csv = new CsvReader(reader, config);
            var records = csv.GetRecords<BerlinCsvEvent>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            foreach (var ev in records)
            {
                var dateVon = ParseGermanDate(ev.von);
                var dateBis = ParseGermanDate(ev.bis);

                //SQL befehl der überprüft ob werte schon exestieren
                var cmdText = @"
                MERGE INTO BerlinEvents AS target
                USING (SELECT @Id AS Id, @OriginalId AS OriginalId) AS source
                ON target.OriginalId = source.OriginalId

                WHEN NOT MATCHED THEN
                    INSERT (
                         Id, OriginalId, Kategorie, Bezirk, Bezeichnung, Strasse, PLZ,
                         Von, Bis, Zeit, Veranstalter, Mail, WWW, Barrierefreiheit, Bemerkungen
                    )
                    VALUES (
                        @Id, @OriginalId, @Kategorie, @Bezirk, @Bezeichnung, @Strasse, @PLZ,
                        @Von, @Bis, @Zeit, @Veranstalter, @Mail, @WWW, @Barrierefreiheit, @Bemerkungen
                    );
                ";

                using var cmd = new SqlCommand(cmdText, conn);


                string kategorie = "Straßenfest"; // fest für diese URL
                string prefix = "";

                switch (kategorie)
                {
                    case "Straßenfest": prefix = "SF"; break;
                    case "Wochenmarkt": prefix = "WM"; break;
                    case "Kunstmarkt": prefix = "KM"; break;
                    default: prefix = kategorie.Substring(0, 2).ToUpper(); break;
                }

                int originalId = ev.id;
                string idMitPrefix = $"{prefix}{originalId}";

                // Wir verwenden (object?)ev.xyz ?? DBNull.Value, weil SQL kein C#-null akzeptiert.
                // CSV-Felder können leer sein -> ev.xyz ist dann null.
                // Der Ausdruck wandelt den Wert zunächst in ein object um,
                // und falls er null ist, wird stattdessen DBNull.Value gespeichert.
                // Dadurch kann SQL den Wert korrekt als NULL einfügen.
                cmd.Parameters.AddWithValue("@Id", idMitPrefix);
                cmd.Parameters.AddWithValue("@OriginalId", originalId);
                cmd.Parameters.AddWithValue("@Kategorie", kategorie);
                cmd.Parameters.AddWithValue("@Bezirk", (object?)ev.bezirk ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Bezeichnung", (object?)ev.bezeichnung ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Strasse", (object?)ev.strasse ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PLZ", (object?)ev.plz ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Von", (object?)dateVon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Bis", (object?)dateBis ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Zeit", (object?)ev.zeit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Veranstalter", (object?)ev.veranstalter ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Mail", (object?)ev.mail ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@WWW", (object?)ev.www ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Barrierefreiheit", (object?)ev.barrierefreiheit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Bemerkungen", (object?)ev.bemerkungen ?? DBNull.Value);

                await cmd.ExecuteNonQueryAsync();
            }
        }

        private DateTime? ParseGermanDate(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return null;

            if (DateTime.TryParseExact(
                    s.Trim(),
                    "dd.MM.yyyy",
                    CultureInfo.GetCultureInfo("de-DE"),
                    DateTimeStyles.None,
                    out var dt))
            {
                return dt;
            }

            return null;
        }
    }
}

