using CsvHelper;
using CsvHelper.Configuration;
using Event_Map;
using Event_Map.Infrastructure;
using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using MySqlConnector;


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
            };

            //Configuration for CSV
            //id;kategorie;bezirk;bezeichnung;plz;...
            var config = new CsvConfiguration(CultureInfo.GetCultureInfo("de-DE"))
            {
                Delimiter = ";",
                HasHeaderRecord = true
            };

            await using var conn = Db.CreateConnection();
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

                    await using var cmd = new MySqlCommand(Sql.Events.UpsertBerlin, conn);

                    cmd.Parameters.AddWithValue("@Id", idMitPrefix);
                    cmd.Parameters.AddWithValue("@Source", "Berlin");
                    cmd.Parameters.AddWithValue("@OriginalId", originalId.ToString());

                    cmd.Parameters.AddWithValue("@Name", DbValue(ev.bezeichnung));
                    cmd.Parameters.AddWithValue("@Category", DbValue(provider.Kategorie));
                    cmd.Parameters.AddWithValue("@SubCategory", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Artist", DBNull.Value);

                    cmd.Parameters.AddWithValue("@VenueName", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Street", DbValue(ev.strasse));
                    cmd.Parameters.AddWithValue("@ZipCode", DbValue(ev.plz));
                    cmd.Parameters.AddWithValue("@City", DbValue(ev.bezirk));
                    cmd.Parameters.AddWithValue("@Country", "DE");

                    cmd.Parameters.AddWithValue("@Lat", DBNull.Value); //kann raus
                    cmd.Parameters.AddWithValue("@Long", DBNull.Value); //kann raus
                    cmd.Parameters.AddWithValue("@Latitude", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Longitude", DBNull.Value);

                    cmd.Parameters.AddWithValue("@StartDateTime", DbValue(dateVon));
                    cmd.Parameters.AddWithValue("@EndDateTime", DbValue(dateBis));
                    cmd.Parameters.AddWithValue("@TimeInfoRaw", DbValue(ev.zeit));

                    cmd.Parameters.AddWithValue("@Url", DbValue(ev.www));
                    cmd.Parameters.AddWithValue("@Email", DbValue(ev.mail));
                    cmd.Parameters.AddWithValue("@Organizer", DbValue(ev.veranstalter));

                    cmd.Parameters.AddWithValue("@Accessibility", DbValue(ev.barrierefreiheit));
                    cmd.Parameters.AddWithValue("@Description", DbValue(ev.bemerkungen));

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
        private DateTime? ParseGermanDate(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            input = input.Trim();

            //allowed Date Format
            string[] allowedFormats = new[]
            {
            "dd.MM.yyyy", // 01.12.2025
            "d.MM.yyyy",  // 1.12.2025
            "dd.M.yyyy",  // 01.1.2025
            "d.M.yyyy",   // 1.1.2025
            "dd.MM.yy",   // 01.12.25
            "d.MM.yy",    // 1.12.25
            "dd.M.yy",    // 01.1.25
            "d.M.yy"      // 1.1.25
            };

            //parse input
            if (DateTime.TryParseExact(input, allowedFormats,
                CultureInfo.GetCultureInfo("de-DE"),
                DateTimeStyles.None,
                out DateTime parsed))
            {
                return parsed;
            }
            return null;
        }
    }
}