using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    //https://developer.ticketmaster.com/products-and-docs/apis/discovery-api/v2/#search-venues-v2
    public class TicketmasterRoot
    {
        public TicketmasterEmbedded _embedded { get; set; }
    }

    public class TicketmasterEmbedded
    {
        public List<TicketmasterEvent> events { get; set; }
    }

    public class TicketmasterEvent
    {
        public string id { get; set; }
        public string name { get; set; }
        public TicketmasterDates dates { get; set; }
        public string url { get; set; }

        public TicketmasterEmbeddedVenues _embedded { get; set; }
        public List<TicketmasterClassification> classifications { get; set; }
        public string info { get; set; }       
        public string pleaseNote { get; set; }
    }

    public class TicketmasterDates
    {
        public TicketmasterStart start { get; set; }
    }

    public class TicketmasterStart
    {
        public string localDate { get; set; } 
        public string localTime { get; set; }  
    }

    public class TicketmasterEmbeddedVenues
    {
        public List<TicketmasterVenue> venues { get; set; }
        public List<TicketmasterAttraction> attractions { get; set; }
    }

    public class TicketmasterVenue
    {
        public string name { get; set; }
        public TicketmasterCity city { get; set; }
        public string postalCode { get; set; }
        public TicketmasterCountry country { get; set; }
        public TicketmasterAddress address { get; set; }
        public TicketmasterLocation location { get; set; }
    }

    public class TicketmasterCity
    {
        public string name { get; set; }
    }

    public class TicketmasterCountry
    {
        public string name { get; set; }
        public string countryCode { get; set; }
    }

    public class TicketmasterAddress
    {
        public string line1 { get; set; }
    }

    public class TicketmasterLocation
    {
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class TicketmasterClassification
    {
        public TicketmasterGenre genre { get; set; }
        public TicketmasterSegment segment { get; set; }
    }

    public class TicketmasterGenre
    {
        public string name { get; set; } 
    }

    public class TicketmasterSegment
    {
        public string name { get; set; } 
    }

    public class TicketmasterAttraction
    {
        public string name { get; set; } 
    }
}

