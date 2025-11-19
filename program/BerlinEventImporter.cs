using CsvHelper;
using CsvHelper.Configuration;
using Event_Map;
using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Security.Policy;
using System.Threading.Tasks;
using System.Collections.Generic;


namespace Event_Map
{
    public class BerlinEventImporter
    { 
        public async Task UpdateDatabaseFromBerlinAsync()
        {
            //Create a Http Connection
            //start stream to url and read the Stream in UFT8 Format.
            using var client = new HttpClient();

            var urls = new List<string>
            {
            "https://www.berlin.de/sen/web/service/maerkte-feste/strassen-volksfeste/index.php/index/all.csv?q=",
            //"https://www.berlin.de/sen/web/service/maerkte-feste/weihnachtsmaerkte/index.php/index/all.csv?q=",
            };

            //Configuration for CSV
            //id;kategorie;bezirk;bezeichnung;plz;...
            var config = new CsvConfiguration(CultureInfo.GetCultureInfo("de-DE"))
            {
                Delimiter = ";",
                HasHeaderRecord = true
            };

            //sql Connection
            var connectionString = "Server=eventmap-sqlserver.database.windows.net;Database=eventmapdb;User Id=sqladmin;Password=XvME253g00C5;Encrypt=True;";
            using var conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            //Loop for all URLS
            foreach(var url in urls)
            {
                var (kategorie, prefix) = GetCategoryFromUrl(url);
                //load CSVstream
                using var stream = await client.GetStreamAsync(url);
                using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);

                //convert stream to CSV-Object
                using var csv = new CsvReader(reader, config);
                //give Data to BerlinCsvEvent
                var records = csv.GetRecords<BerlinCsvEvent>();

                foreach (var ev in records)
                {
                    var dateVon = ParseGermanDate(ev.von);
                    var dateBis = ParseGermanDate(ev.bis);

                    //SQL befehl der überprüft ob werte schon exestieren
                    var cmdText = @"
                    MERGE INTO BerlinEvents AS target
                    USING (SELECT @Id AS Id) AS source
                    ON target.Id = source.Id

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

                    //Set id and prefix
                    int originalId = ev.id;
                    string idMitPrefix = $"{prefix}{originalId}";


                    //magic
                    //adds Parameters to cmdText
                    cmd.Parameters.AddWithValue("@Id", idMitPrefix);
                    cmd.Parameters.AddWithValue("@OriginalId", originalId);
                    cmd.Parameters.AddWithValue("@Kategorie", kategorie);
                    cmd.Parameters.AddWithValue("@Bezirk", DbValue(ev.bezirk));
                    cmd.Parameters.AddWithValue("@Bezeichnung", DbValue(ev.bezeichnung));
                    cmd.Parameters.AddWithValue("@Strasse", DbValue(ev.strasse));
                    cmd.Parameters.AddWithValue("@PLZ", DbValue(ev.plz));
                    cmd.Parameters.AddWithValue("@Von", DbValue(dateVon));
                    cmd.Parameters.AddWithValue("@Bis", DbValue(dateBis));
                    cmd.Parameters.AddWithValue("@Zeit", DbValue(ev.zeit));
                    cmd.Parameters.AddWithValue("@Veranstalter", DbValue(ev.veranstalter));
                    cmd.Parameters.AddWithValue("@Mail", DbValue(ev.mail));
                    cmd.Parameters.AddWithValue("@WWW", DbValue(ev.www));
                    cmd.Parameters.AddWithValue("@Barrierefreiheit", DbValue(ev.barrierefreiheit));
                    cmd.Parameters.AddWithValue("@Bemerkungen", DbValue(ev.bemerkungen));
                    //send cmd command with all Parameters to SQL
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }
        
        //check URL and set Prefix and Kategorie
        private (string Kategorie, string Prefix) GetCategoryFromUrl(string url)
        {
            if (url.Contains("strassen-volksfeste"))
                return ("Straßenfest", "SF");

            if (url.Contains("weihnachtsmaerkte"))
                return ("Weihnachtsmarkt", "WMK");

            return ("Unbekannt", "EV");
        }

        //if value = Null then DBNull
        //if value != Null then value
        private object DbValue(object? value){
            return value ?? DBNull.Value;
        }

        //muss noch bearbeitet werden das auch 1.1.24 erkannt wird und in 01.01.2024 Formatiert wird.
        //https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tryparseexact?view=net-9.0&utm_source=chatgpt.com
        private DateTime? ParseGermanDate(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return null;
            }
            string input = s.Trim();
            DateTime parsedDate;
            bool success = DateTime.TryParseExact(
                input,
                "dd.MM.yyyy",
                CultureInfo.GetCultureInfo("de-DE"),
                DateTimeStyles.None,
                out parsedDate
            );
            if (success)
            {
                return parsedDate;
            }
            return null;
        }
    }
}