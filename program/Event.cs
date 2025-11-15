using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class Event
    {

        public string Title{get; set;}
        public string Description{get; set;}

        public DateTime Date{get; set;}

        private List<RegisteredUser> participants = new List<RegisteredUser>();

        public void AddPaticipant(RegisteredUser user)
        {

        }

        public void RemovePaticipant(RegisteredUser user)
        {

        }
    }
}
