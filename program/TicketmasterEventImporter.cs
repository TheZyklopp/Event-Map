using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Event_Map
{
    public class TicketmasterEventImporter
    {
        public async Task UpdateDatabaseFromTicketmasterAsync()
        {
            //sql and Ticketmaster API
            var connectionString = "Server=eventmap-sqlserver.database.windows.net;Database=eventmapdb;User Id=sqladmin;Password=XvME253g00C5;Encrypt=True;";
            var api = "WZDPwMuOgLowtzjX3oA1Olgjh3XknrU4";
            var size = 200;
            int page = 0;
            bool hasMore = true;

            using var client = new HttpClient();
            using var conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            while (hasMore)
            {
                var url =
                    $"https://app.ticketmaster.com/discovery/v2/events.json" +
                    $"?apikey={api}&countryCode=DE&city=Berlin&size={size}&page={page}";

                //HTTP-Request
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                //Convert raw JSON to string
                var json = await response.Content.ReadAsStringAsync();


                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                //Stop if no events returned
                var root = JsonSerializer.Deserialize<TicketmasterRoot>(json, options);

                if (root?._embedded?.events == null || !root._embedded.events.Any())
                {
                    hasMore = false;
                }
                else
                {
                    //loop to all events
                    foreach (var ev in root._embedded.events)
                    {

                        var id = "TM" + ev.id;

                        DateTime? startDateTime = null;
                        DateTime? endDateTime = null;

                        if (ev.dates?.start?.localDate != null)
                        {
                            var datePart = ev.dates.start.localDate;
                            var timePart = ev.dates.start.localTime;

                            if (string.IsNullOrWhiteSpace(timePart))
                                timePart = "00:00:00";

                            if (DateTime.TryParse($"{datePart} {timePart}", out var dt))
                            {
                                startDateTime = dt;
                                endDateTime = dt; //Ticketmaster usually has only start date
                            }
                        }

                        //Venue-Data
                        var venue = ev._embedded?.venues?.FirstOrDefault();
                        string city = venue?.city?.name;
                        string street = venue?.address?.line1;
                        string zip = venue?.postalCode;
                        string country = venue?.country?.countryCode ?? "DE";
                        string venueName = venue?.name;

                        //Convert lat & lon from string to double
                        double? lat = null;
                        double? lon = null;

                        if (venue?.location?.latitude != null &&
                            double.TryParse(venue.location.latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedLat))
                        {
                            lat = parsedLat;
                        }

                        if (venue?.location?.longitude != null &&
                            double.TryParse(venue.location.longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedLon))
                        {
                            lon = parsedLon;
                        }

                        //Extract Genre + Category + Artist
                        var mainClass = ev.classifications?.FirstOrDefault();
                        string category = mainClass?.segment?.name;
                        string subCategory = mainClass?.genre?.name;
                        //artist / band
                        var mainAttraction = ev._embedded?.attractions?.FirstOrDefault();
                        string artist = mainAttraction?.name;
                        //Description text if available
                        string description = ev.info ?? ev.pleaseNote;

                        //insert db
                        var cmdText = @"
                        IF NOT EXISTS (SELECT 1 FROM [dbo].[Events] WHERE [Id] = @Id)
                        BEGIN
                            INSERT INTO [dbo].[Events] (
                                 [Id], [Source], [OriginalId],
                                 [Name], [Category], [SubCategory], [Artist],
                                 [VenueName], [Street], [ZipCode], [City], [Country],
                                 [Latitude], [Longitude],
                                 [StartDateTime], [EndDateTime], [TimeInfoRaw],
                                 [Url], [Email], [Organizer],
                                 [Accessibility], [Description]
                            )
                            VALUES (
                                 @Id, @Source, @OriginalId,
                                 @Name, @Category, @SubCategory, @Artist,
                                 @VenueName, @Street, @ZipCode, @City, @Country,
                                 @Latitude, @Longitude,
                                 @StartDateTime, @EndDateTime, @TimeInfoRaw,
                                 @Url, @Email, @Organizer,
                                 @Accessibility, @Description
                            );
                        END
                        ";

                        using var cmd = new SqlCommand(cmdText, conn);

                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@Source", "Ticketmaster");
                        cmd.Parameters.AddWithValue("@OriginalId", ev.id);

                        cmd.Parameters.AddWithValue("@Name", DbValue(ev.name));
                        cmd.Parameters.AddWithValue("@Category", DbValue(category));
                        cmd.Parameters.AddWithValue("@SubCategory", DbValue(subCategory));
                        cmd.Parameters.AddWithValue("@Artist", DbValue(artist));

                        cmd.Parameters.AddWithValue("@VenueName", DbValue(venueName));
                        cmd.Parameters.AddWithValue("@Street", DbValue(street));
                        cmd.Parameters.AddWithValue("@ZipCode", DbValue(zip));
                        cmd.Parameters.AddWithValue("@City", DbValue(city));
                        cmd.Parameters.AddWithValue("@Country", DbValue(country));

                        cmd.Parameters.AddWithValue("@Latitude", DbValue(lat));
                        cmd.Parameters.AddWithValue("@Longitude", DbValue(lon));

                        cmd.Parameters.AddWithValue("@StartDateTime", DbValue(startDateTime));
                        cmd.Parameters.AddWithValue("@EndDateTime", DbValue(endDateTime));
                        cmd.Parameters.AddWithValue("@TimeInfoRaw", DBNull.Value);

                        cmd.Parameters.AddWithValue("@Url", DbValue(ev.url));
                        cmd.Parameters.AddWithValue("@Email", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Organizer", DBNull.Value);

                        cmd.Parameters.AddWithValue("@Accessibility", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Description", DbValue(description));

                        await cmd.ExecuteNonQueryAsync();

                        
                    }
                    page++;
                }
            }
        }

        // Helper: Converts C# null to SQL NULL automatically.
        private object DbValue(object? value)
        {
            return value ?? DBNull.Value;
        }
    }
}
