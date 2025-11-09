using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal interface IEventProvider
    {
        List<Event> FetchEvents();
    }
}
