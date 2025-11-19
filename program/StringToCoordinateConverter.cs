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
        // dictionary for adresses => map coordinates
        private readonly Dictionary<string, PointLatLng> addressToCoordinatesDict = new Dictionary<string, PointLatLng>();

    }
}
