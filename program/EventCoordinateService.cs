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

        // gets the streetname from the database, when you input a matching ID from the database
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
        // gets the postalcode from the database, when you input a matching ID from the database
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
        //the function returns the coordinates of an event from the database when you input the matching ID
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

        //uses a foreach loop to get all coordinates from all events as a PointLatLng list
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

        //return a string of the coordinates of an event, which matches the input ID
        //was used to test the previous functions (no further use)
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
