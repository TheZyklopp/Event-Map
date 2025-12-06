using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using GMap.NET;

namespace Event_Map
{
    internal class EventManager
    {
        private readonly string _connectionString = "Server=eventmap-sqlserver.database.windows.net;Database=eventmapdb;User Id=sqladmin;Password=XvME253g00C5;Encrypt=True;";

        //public string GetEventDataByID(int id)
        //{
        //    string result = "";

        //    using (SqlConnection connection = new SqlConnection(_connectionString))
        //    {
        //        connection.Open();
        //        string query = "";
        //    }
        //}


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

        public Adress CreateAdressFromId (string eventID)
        {
            Adress adress = new Adress();
            adress.Street = GetStreetById(eventID);
            adress.PostalCode = GetPostalCodeById(eventID);
            return adress;
        }

        public PointLatLng CreateCoordinatesFromId (string eventID)
        {
            Adress adress = CreateAdressFromId(eventID);

            StringToCoordinateConverter converter = new StringToCoordinateConverter();
            string fullAdress = adress.GiveFullAdress();

            PointLatLng eventCoordinates = new PointLatLng();
            eventCoordinates = converter.GetCoordinatesFromAddress(fullAdress);
            return eventCoordinates;
        }

        public double ConvertPointLatIntoDouble (PointLatLng point)
        {
            double lat = point.Lat;
            return lat;
        }

        public double ConvertPointLngIntoDouble (PointLatLng point)
        {
            double lng = point.Lng;
            return lng;
        }

        public void UpdateCoordinatesInDB (string eventID)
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

        public void UpdateCoordinatesForAllEvents()
        {
            List<string> allEventIds = new List<string>();

            // 1. Alle IDs aus der DB holen
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Id FROM BerlinEvents";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allEventIds.Add(reader["Id"].ToString());
                    }
                }
            }

            // 2. Für jede ID die Koordinaten berechnen und speichern
            foreach (string eventId in allEventIds)
            {
                try
                {
                    UpdateCoordinatesInDB(eventId); // deine bestehende Methode
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler bei EventID {eventId}: {ex.Message}");
                }
            }

            MessageBox.Show("Koordinaten für alle Events wurden aktualisiert.");
        }


        public string ShowCoordinatesAsString (string eventID)
        {
            PointLatLng coordinates = CreateCoordinatesFromId(eventID);
            return coordinates.ToString();
        }

        //public List<Event> LoadEvents()
        //{

        //}
        public void SaveUserEvent(RegisteredUser participantionUser, Event e)
        {

        }
        public void AddEvent(string adress)
        {


        }
        public void DeleteEvent(Event e)
        {

        }

    }
}

