using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper.Configuration;

namespace Event_Map
{
    // CSV mapping for "Straßenfeste".
    // Defines how CSV are mapped to the BerlinCsvEvent model.
    public sealed class StrassenfestMap : ClassMap<BerlinCsvEvent>
    {
        public StrassenfestMap()
        {
            Map(m => m.id).Name("id");
            Map(m => m.bezirk).Name("bezirk");
            Map(m => m.bezeichnung).Name("bezeichnung");
            Map(m => m.strasse).Name("strasse");
            Map(m => m.plz).Name("plz");
            Map(m => m.von).Name("von");
            Map(m => m.bis).Name("bis");
            Map(m => m.zeit).Name("zeit");
            Map(m => m.veranstalter).Name("veranstalter");
            Map(m => m.mail).Name("mail");
            Map(m => m.www).Name("www");
            Map(m => m.barrierefreiheit).Name("barrierefreiheit");
            Map(m => m.bemerkungen).Name("bemerkungen");
        }
    }
}
