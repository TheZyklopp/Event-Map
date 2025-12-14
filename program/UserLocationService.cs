using GMap.NET;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;



namespace Event_Map
{
    internal class UserLocationService
    {
        private PointLatLng _userLocation = new PointLatLng();

        //ChatGPT Promt : Wie würde eine Methode aussehen, um über meine IP Adresse meinen Standort zu ermitteln.
        // !!! THIS VARIANT OF GETTING THE LOCATION IS VERY INACCURATE, SO WE NEED AN ALTERNATIVE !!!
        //uses ipinfo.io to get coordinates from the Users IP adress
        //async Task is used, so the UI doesnt freeze while this method tries to get the coordinates
        public async Task GetLocationByIPAsync()
        {
            try
            {
                using var client = new HttpClient(); //used for HTTP-request, using so it gets removed afterwards
                client.DefaultRequestHeaders.Add("User-Agent", "C# App"); // Adds Header to the request, so the site knows where the request comes from
                var json = await client.GetStringAsync("https://ipinfo.io/json"); // gets information back as a string
                var doc = JsonDocument.Parse(json); // converts JSON string into a JsonDocuments

                var loc = doc.RootElement.GetProperty("loc").GetString(); // gets the coordinates Lat/Lng from loc as a string
                var parts = loc.Split(','); // split the string at ","

                //CultureInfo.InvariantCulture fixes the problem, so a point counts a decimal seperator
                double lat = double.Parse(parts[0], CultureInfo.InvariantCulture); //gets lat from the string
                double lng = double.Parse(parts[1], CultureInfo.InvariantCulture); //gets lng from the string

                _userLocation.Lat = lat; 
                _userLocation.Lng = lng;
            }
            // if it fails make the coordinates (0,0)
            catch
            {
                _userLocation.Lat = 0;
                _userLocation.Lng = 0;
            }
        }

        // Shows the location on the map based of the IP Adress
        // await is await is needed because the coordinates need to be determined first
        public async Task ShowLocationOnMapByIP(MapController mapController)
        {
            await GetLocationByIPAsync();
            mapController.CreateMarkerOnMap(_userLocation, "blue");
        }



    
    }
}
