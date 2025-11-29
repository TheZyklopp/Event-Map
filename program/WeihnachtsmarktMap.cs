using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    // CSV mapping for "Weihnachtsmarkt".
    // Defines how CSV are mapped to the BerlinCsvEvent model.
    public sealed class WeihnachtsmarktMap : ClassMap<BerlinCsvEvent>
    {
        public WeihnachtsmarktMap()
        {

            Map(m => m.id).Name("id");               
            Map(m => m.bezirk).Name("bezirk");       
            Map(m => m.bezeichnung).Name("name"); 
            Map(m => m.strasse).Name("strasse");     
            Map(m => m.plz).Name("plz_ort");       
            Map(m => m.von).Name("von"); 
            Map(m => m.bis).Name("bis");             
            Map(m => m.zeit).Name("oeffnungszeiten");
            Map(m => m.veranstalter).Name("veranstalter");
            Map(m => m.mail).Name("email");
            Map(m => m.www).Name("www");
            Map(m => m.barrierefreiheit).Name("barrierefreiheit");
            Map(m => m.bemerkungen).Name("bemerkungen");
        }
    }
}
