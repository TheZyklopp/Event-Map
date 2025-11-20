using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Device.Location;

namespace Event_Map
{
    internal class RegisteredUser : IUser
    {

        private double latitude;
        private double longitude;
        //[Key]
        //// [Key] tells the database: "This is the unique ID" (Primary Key)
        //public int UserId { get; private set; }


        [Required]
        [StringLength(100)]
        // [Required] means: This field cannot be empty in the database
        // [StringLength] means: Maximum 100 characters allowed
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        // Checks if it is a real email format
        public string Email { get; set; }


        [Required]
        // Stores the securely hashed version of the password .
        public string PasswordHash { get; set; } // We store the password encrypted

        // The list of events the user has joined.
        private List<Event> joinedEvents = new List<Event>();



        // Returns the role of the user, essential for UI access control (RBAC).
        public string GetRole() { return "Registered User"; }

        public string GetName()
        {
            return Name;
        }

        // Retrieves the user's current location coordinates.
        public (double, double) GetLocation()
        {
            // Logic: Call the LocationService to get the coordinates.
            return (0.0, 0.0);
        }

        // Allows the user to browse and filter all public events (same as Guest).
        public List<Event> BrowseEvents()
        {
            // Logic: Call DatabaseManager to fetch all public events.
            return new List<Event>();
        }


        // Registers the user for an event (participation).
        public void JoinEvent(Event e)
        {
            // Logic: Adds the event to the joinedEvents list and saves participation in the DB (dbo.EventTeilnahme).
        }

        // Unregisters the user from an event.
        public void LeaveEvent(Event e)
        {
            // Logic: Removes participation from the joinedEvents list and deletes the record from the DB.
        }

        // Returns a list of all events the user has joined.
        public List<Event> GetJoinedEvents()
        {
            // Logic: Loads or returns the list of joined events.
            return joinedEvents;
        }       
        // Promotes the user to an Admin object.
        public Admin PromoteToAdmin()
        {
            // Logic: Updates the 'Role' field in the database to "Admin" and returns a new Admin instance.
            return new Admin();
        }               

    }
}
