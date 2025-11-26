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

            Map(m => m.id).Name("id");               // oder "ID"
            Map(m => m.bezirk).Name("bezirk");       // oder z.B. "stadtteil"
            Map(m => m.bezeichnung).Name("name"); // oder "name"
            Map(m => m.strasse).Name("strasse");     // oder "adresse"
            Map(m => m.plz).Name("plz_ort");             // oder "postleitzahl"
            Map(m => m.von).Name("von");             // oder "start"
            Map(m => m.bis).Name("bis");             // oder "ende"
            Map(m => m.zeit).Name("oeffnungszeiten");
            Map(m => m.veranstalter).Name("veranstalter");
            Map(m => m.mail).Name("email");
            Map(m => m.www).Name("www");
            Map(m => m.barrierefreiheit).Name("barrierefreiheit");
            Map(m => m.bemerkungen).Name("bemerkungen");
        }
    }
}
