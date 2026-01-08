using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GMap.NET;
using GMap.NET.MapProviders;


namespace Event_Map
{
    
    internal class StringToCoordinateConverter
    {
       
        // Converts a adress (string) into coordinates (PointLatLng)
        public PointLatLng GetCoordinatesFromString(string address)
        {
            // variable which shows if the input adress exists
            // GeoStatusCode.OK => everthing is OK ; GeoStatusCode.ZERO_Results => no Adress found ; GeoStatusCode.ERROR => Error ...
            // everything other than GeoCoderStatus.OK doesnt seem to work !!!
            GeoCoderStatusCode status; 

            // uses OpenStreetMap to convert the adress into a PointLatLng
            // GetPoint needs an adress and a GeocoderstatusCode
            var point = GMapProviders.OpenStreetMap.GetPoint(address, out status); 

            // if the GeoStatusCode is OK and point is not null return the point else it will return the Point(0,0)(bad)(change later)
          if (status == GeoCoderStatusCode.OK && point != null)
            {
                return (PointLatLng)point;
            }
          else
            {
                //MessageBox.Show("Die Adresse konnte nicht zugeordnet werden");
                return new PointLatLng(0, 0);
            }
            
        }

        //uses Adress as an input to get Coordinates for later use
        public PointLatLng GetCoordinatesFromAdress (Adress adress)
        {
            if (adress == null) return new PointLatLng(0, 0);
            return GetCoordinatesFromString(adress.GiveFullAdress());
        }

    }
}
