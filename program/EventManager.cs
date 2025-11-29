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

            MessageBox.Show(street);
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

            MessageBox.Show(postalCode);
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

