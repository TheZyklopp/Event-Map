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
            using var client = new HttpClient();

            //eventprovider erstellen.
            var providers = new List<EventProvider>
{
            new EventProvider
            {
                Url = "https://www.berlin.de/sen/web/service/maerkte-feste/strassen-volksfeste/index.php/index/all.csv?q=",
                Kategorie = "Straßenfest",
                Prefix = "SF"
            },
            new EventProvider
            {
                Url = "https://www.berlin.de/sen/web/service/maerkte-feste/weihnachtsmaerkte/index.php/index/all.csv?q=",
                Kategorie = "Weihnachtsmarkt",
                Prefix = "WMK"
            },
            /*new EventProvider
            {
                Url = "https://www.berlin.de/sen/web/service/maerkte-feste/wochen-troedelmaerkte/index.php/index/all.csv?q=",
                Kategorie = "Wochenmarkt",
               Prefix = "WTM"
            }*/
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

            //Loop for all providers
            foreach(var provider in providers)
            {
                // Load CSV stream from URL
                using var stream = await client.GetStreamAsync(provider.Url);
                using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                using var csv = new CsvReader(reader, config);

                if (provider.Prefix == "SF")
                {
                    // Registers the mapping rules defined in StrassenfestMap.
                    csv.Context.RegisterClassMap<StrassenfestMap>();
                }
                else if (provider.Prefix == "WMK")
                {
                    csv.Context.RegisterClassMap<WeihnachtsmarktMap>();
                }

                // Converts each row of the CSV file into a BerlinCsvEvent object
                var records = csv.GetRecords<BerlinCsvEvent>();

                foreach (var ev in records)
                {
                    var dateVon = ParseGermanDate(ev.von);
                    var dateBis = ParseGermanDate(ev.bis);

                    //ID with prefix
                    int originalId = ev.id;
                    string idMitPrefix = $"{provider.Prefix}{originalId}";

                    // SQL MERGE command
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

                    //connect with SQL
                    using var cmd = new SqlCommand(cmdText, conn);

                    // Add parameters to SQL command
                    cmd.Parameters.AddWithValue("@Id", idMitPrefix);
                    cmd.Parameters.AddWithValue("@OriginalId", originalId);
                    cmd.Parameters.AddWithValue("@Kategorie", provider.Kategorie);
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

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }
        
        //if value = Null then DBNull.
        //if value != Null then value
        private object DbValue(object? value){
            return value ?? DBNull.Value;
        }

        //Check if Date is in the correct Format.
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