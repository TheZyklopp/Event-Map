using GMap.NET;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using System.Drawing.Imaging;
using Event_Map.Infrastructure;

namespace Event_Map
{
    internal class EventCoordinateService
    {
        private static readonly Dictionary<string, string> _categoryCache = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly object _cacheLock = new object();

        // gets the streetname from the database, when you input a matching ID from the database
        public string GetStreetById(string eventId)
        {
            string street = "";

            using (MySqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(Sql.Events.SelectStreetById, conn))
                {
                    cmd.Parameters.AddWithValue("@eventId", eventId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            street = reader["Street"].ToString();
                        }
                    }
                }
            }

            return street;
        }
        // gets the postalcode from the database, when you input a matching ID from the database
        public string GetPostalCodeById(string eventId)
        {
            string postalCode = "";

            using (MySqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(Sql.Events.SelectZipById, conn))
                {
                    cmd.Parameters.AddWithValue("@eventId", eventId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            postalCode = reader["ZipCode"].ToString();
                        }
                    }
                }
            }

            return postalCode;
        }


        //creates an adress from streetname and the postalcode,when you input a matching ID from the database
        public Adress CreateAdressFromId(string eventID)
        {
            Adress adress = new Adress();
            adress.Street = GetStreetById(eventID);
            adress.PostalCode = GetPostalCodeById(eventID);
            return adress;
        }

        // uses a stringToCoordinateConverter to create a PointLatLng from the adress, when you input a matching ID from the database
        public PointLatLng CreateCoordinatesFromId(string eventID)
        {
            Adress adress = CreateAdressFromId(eventID);

            StringToCoordinateConverter converter = new StringToCoordinateConverter();
            string fullAdress = adress.GiveFullAdress();

            PointLatLng eventCoordinates = new PointLatLng();
            eventCoordinates = converter.GetCoordinatesFromString(fullAdress);
            return eventCoordinates;
        }
        // converts the latitude part of a PointLatLng into a double (not used)
        public double ConvertPointLatIntoDouble(PointLatLng point)
        {
            double lat = point.Lat;
            return lat;
        }
        // converts the longitude part of a PointLatLng into a double (not used)
        public double ConvertPointLngIntoDouble(PointLatLng point)
        {
            double lng = point.Lng;
            return lng;
        }
        // when you input an ID of an event from the database, the function writes the matching coordinates of the event into the database
        public void UpdateCoordinatesInDB(string eventID)
        {
            PointLatLng coordinates = CreateCoordinatesFromId(eventID);

            double lat = coordinates.Lat;
            double lng = coordinates.Lng;

            using (MySqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(Sql.Events.UpdateCoordinatesById, conn))
                {
                    cmd.Parameters.AddWithValue("@lat", lat);
                    cmd.Parameters.AddWithValue("@lng", lng);
                    cmd.Parameters.AddWithValue("@eventID", eventID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateCoordinatesForAllPublicEvents()
        {
            List<string> allEventIds = new List<string>();

            using (MySqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(Sql.Events.SelectIdAll, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allEventIds.Add(reader["Id"].ToString());
                    }
                }
            }

            foreach (string eventId in allEventIds)
            {
                try
                {
                    UpdateCoordinatesInDB(eventId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler bei EventID {eventId}: {ex.Message}");
                }
            }

            MessageBox.Show("Koordinaten für alle Events wurden aktualisiert.");
        }

        public PointLatLng GetOneCoordinateFromDB (string eventID)
        {
            PointLatLng coordinates = new PointLatLng();

            using (MySqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(Sql.Events.SelectLatLngById, conn))
                {
                    cmd.Parameters.AddWithValue("@eventID", eventID);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            double lat = Convert.ToDouble(reader["Latitude"]);
                            double lng = Convert.ToDouble(reader["Longitude"]);

                            coordinates.Lat = lat;
                            coordinates.Lng = lng;
                        }
                        else
                        {
                            MessageBox.Show("Es wurde für die genannte EventID keine Koordinaten gefunden");
                        }
                    }
                }
            }
            return coordinates;
        }

        public List<PointLatLng> GetAllPublicEventCoordinatesFromDB ()
        {
            List<PointLatLng> coordinatesList = new List<PointLatLng>();

            using (MySqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(Sql.Events.SelectLatLngAll, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double lat = Convert.ToDouble(reader["Latitude"]);
                            double lng = Convert.ToDouble(reader["Longitude"]);

                            coordinatesList.Add(new PointLatLng(lat, lng));
                            
                        }
                    }
                }
            }
            return coordinatesList;
        }

        public string ShowCoordinatesAsString(string eventID)
        {
            PointLatLng coordinates = CreateCoordinatesFromId(eventID);
            return coordinates.ToString();
        }


        public List<(string Id, PointLatLng Coordinates)> GetAllEventIdsWithCoordinates()
        {
            var list = new List<(string Id, PointLatLng Coordinates)>();

            using (MySqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(Sql.Events.SelectIdLatLngCategoryAll, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader["Id"]?.ToString() ?? string.Empty;

                        double lat = reader["Latitude"] is DBNull ? 0.0 : Convert.ToDouble(reader["Latitude"]);
                        double lng = reader["Longitude"] is DBNull ? 0.0 : Convert.ToDouble(reader["Longitude"]);

                        string category = reader["Category"] is DBNull ? string.Empty : reader["Category"].ToString() ?? string.Empty;

                        var pt = new PointLatLng(lat, lng);
                        list.Add((id, pt));

                        if (!string.IsNullOrWhiteSpace(id))
                        {
                            lock (_cacheLock)
                            {
                                if (!_categoryCache.ContainsKey(id))
                                {
                                    _categoryCache[id] = category;
                                }
                            }
                        }
                    }
                }
            }

            return list;
        }

        public List<(string Id, PointLatLng Coordinates, DateTime? StartDateTime, DateTime? EndDateTime)> GetAllEventIdsWithCoordinatesAndDateRange()
        {
            var list = new List<(string Id, PointLatLng Coordinate, DateTime? StartDateTime, DateTime? EndDateTime)>();

            using (MySqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(Sql.Events.SelectIdLatLngDatesCategoryAll, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader["Id"]?.ToString() ?? string.Empty;

                        double lat = reader["Latitude"] is DBNull ? 0.0 : Convert.ToDouble(reader["Latitude"]);
                        double lng = reader["Longitude"] is DBNull ? 0.0 : Convert.ToDouble(reader["Longitude"]);

                        DateTime? start = null;
                        DateTime? end = null;

                        try
                        {
                            var valStart = reader["StartDateTime"];
                            if (!(valStart is DBNull))
                            {
                                if (valStart is DateTime dtStart)
                                {
                                    start = dtStart;
                                }
                                else if (DateTime.TryParse(valStart.ToString(), out var parsedStart))
                                {
                                    start = parsedStart;
                                }
                            }
                        }
                        catch
                        {
                            start = null;
                        }

                        try
                        {
                            var valEnd = reader["EndDateTime"];
                            if (!(valEnd is DBNull))
                            {
                                if (valEnd is DateTime dtEnd)
                                {
                                    end = dtEnd;
                                }
                                else if (DateTime.TryParse(valEnd.ToString(), out var parsedEnd))
                                {
                                    end = parsedEnd;
                                }
                            }
                        }
                        catch
                        {
                            end = null;
                        }

                        string category;
                        try
                        {
                            category = reader["Category"] is DBNull ? string.Empty : reader["Category"].ToString() ?? string.Empty;
                        }
                        catch
                        {
                            category = string.Empty;
                        }

                        var pt = new PointLatLng(lat, lng);
                        list.Add((id, pt, start, end));

                        if (!string.IsNullOrWhiteSpace(id))
                        {
                            lock (_cacheLock)
                            {
                                if (!_categoryCache.ContainsKey(id))
                                {
                                    _categoryCache[id] = category;
                                }
                            }
                        }
                    }
                }
            }

            return list;
        }

        public string GetCategoryById(string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId))
            {
                return string.Empty;
            }

            lock (_cacheLock)
            {
                if (_categoryCache.TryGetValue(eventId, out var cached) && !string.IsNullOrWhiteSpace(cached))
                {
                    return cached;
                }

                return string.Empty;
            }
        }
    }
}
