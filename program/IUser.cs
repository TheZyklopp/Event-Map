using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal interface IUser
    {
        
        int UserID {  get; set; }
        string Name {  get; set; }
        string GetRole();
        List<Event> BrowseEvents();
    }
}
