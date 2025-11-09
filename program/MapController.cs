using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class MapController
    {
        private IUser currentUser;
        private UserLocationService locationService;
        private EventManager eventManager;
        private GMap gmap;

        public void SetCurrentUser(IUser u) { }
        public void ShowMap() { }
        public void ShowUserLocation() { }
        public void ShowNearbyEvents(List<Event> events) { }
        public void AddEventForUser(Event e) { }
        public void OnEventClicked(Event e) { }
        public void OnLogin(string username, string password) { }
        public void OnAdminDeleteEvent(int eventID) { }
        public void ShowRoute(Event e) { }
    }
}

