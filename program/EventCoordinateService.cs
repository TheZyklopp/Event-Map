using GMap.NET;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class EventCoordinateService
    {
        //connection string is the Gateway to our Database
        private readonly string _connectionString = "Server=eventmap-sqlserver.database.windows.net;Database=eventmapdb;User Id=sqladmin;Password=XvME253g00C5;Encrypt=True;";

        public string GetStreetById(string eventId)
        {
            string street = "";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT Strasse FROM BerlinEvents WHERE Id = @eventId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@eventId", eventId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            street = reader["Strasse"].ToString();
                        }
                    }
                }
            }

            //MessageBox.Show(street);
            return street;
        }

        public string GetPostalCodeById(string eventId)
        {
            string postalCode = "";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT PLZ FROM BerlinEvents WHERE Id = @eventId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@eventId", eventId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            postalCode = reader["PLZ"].ToString();
                        }
                    }
                }
            }

            // MessageBox.Show(postalCode);
            return postalCode;
        }

        public Adress CreateAdressFromId(string eventID)
        {
            Adress adress = new Adress();
            adress.Street = GetStreetById(eventID);
            adress.PostalCode = GetPostalCodeById(eventID);
            return adress;
        }

        public PointLatLng CreateCoordinatesFromId(string eventID)
        {
            Adress adress = CreateAdressFromId(eventID);

            StringToCoordinateConverter converter = new StringToCoordinateConverter();
            string fullAdress = adress.GiveFullAdress();

            PointLatLng eventCoordinates = new PointLatLng();
            eventCoordinates = converter.GetCoordinatesFromString(fullAdress);
            return eventCoordinates;
        }

        public double ConvertPointLatIntoDouble(PointLatLng point)
        {
            double lat = point.Lat;
            return lat;
        }

        public double ConvertPointLngIntoDouble(PointLatLng point)
        {
            double lng = point.Lng;
            return lng;
        }

        public void UpdateCoordinatesInDB(string eventID)
        {
            PointLatLng coordinates = CreateCoordinatesFromId(eventID);

            double lat = coordinates.Lat;
            double lng = coordinates.Lng;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = @"UPDATE BerlinEvents 
                                 SET Lat = @lat, Lng = @lng
                                 WHERE Id = @eventID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@lat", lat);
                    cmd.Parameters.AddWithValue("@lng", lng);
                    cmd.Parameters.AddWithValue("@eventID", eventID);
                    cmd.ExecuteNonQuery();
                }
            }
            //MessageBox.Show("Die Koordinaten für das gewählte Event wurden in die DB übertragen");
        }

        //ChatGPT Prompt : Ich brauche jetzt eine Methode die UpdateCoordinatesInDB für alle Ids in der Datenbank macht, also eine Schleife
        // creates a List of all IDs from the Database
        // then uses a foreach loop where every ID from the List is used as an Input for UpdateCoordinatesInDB
        // --> Saves Coordinates for each ID in the BerlinEvents Database
        public void UpdateCoordinatesForAllEvents()
        {
            List<string> allEventIds = new List<string>();

            // create SQL connection and read every ID in BerlinEvents
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Id FROM BerlinEvents";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allEventIds.Add(reader["Id"].ToString()); // add every ID in BerlinEvents to the List as a string
                    }
                }
            }

            // uses each ID from the List to update the coordinates in the DB
            // if an error occures caused by an eventId, show the errormessage (try - catch)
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

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Lat, Lng FROM BerlinEvents WHERE Id = @eventID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@eventID", eventID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            double lat = Convert.ToDouble(reader["Lat"]);
                            double lng = Convert.ToDouble(reader["Lng"]);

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

        public List<PointLatLng> GetAllCoordinatesFromDB ()
        {
            List<PointLatLng> coordinatesList = new List<PointLatLng>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Lat, Lng FROM BerlinEvents WHERE Lat IS NOT NULL AND Lng IS NOT NULL";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double lat = Convert.ToDouble(reader["Lat"]);
                            double lng = Convert.ToDouble(reader["Lng"]);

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
            
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Lat, Lng FROM BerlinEvents WHERE Lat IS NOT NULL AND Lng IS NOT NULL";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader["Id"]?.ToString() ?? string.Empty;

                        double lat = reader["Lat"] is DBNull ? 0.0 : Convert.ToDouble(reader["Lat"]);
                        double lng = reader["Lng"] is DBNull ? 0.0 : Convert.ToDouble(reader["Lng"]);

                        var pt = new PointLatLng(lat, lng);
                        list.Add((id, pt));
                    }
                }
            }
            return list;
        }
    }
}
