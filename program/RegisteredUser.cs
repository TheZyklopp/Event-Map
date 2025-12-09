using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Device.Location;

namespace Event_Map
{
    internal class RegisteredUser  //IUser
    {

        private double latitude;
        private double longitude;
        [Key]
        // [Key] tells the database: "This is the unique ID" (Primary Key)
        public int UserId { get; private set; }
        

        [Required]
        [StringLength(100)]
        // [Required] means: This field cannot be empty in the database
        // [StringLength] means: Maximum 100 characters allowed
        public string Name { get; set; }
       
        public string Email { get; set; }
        

        [Required]
        // Stores the securely hashed version of the password .
        public string PasswordHash { get; set; } // We store the password encrypted

        // The list of events the user has joined.
        private List<Event> joinedEvents = new List<Event>();


        // NEW: Property to store the role as defined in the database.
        public string Role { get;  set; }



        //Constructions :
        // 1. Constructor for new registrations (sets default role)
        public RegisteredUser()
        {
            this.Role = "RegisteredUser";
        }

        // 2. Constructor for loading existing users from the database (sets all required fields)
        public RegisteredUser(int userId, string name, string email, string passwordHash, string role) : this()
        {
            this.UserId = userId; // Sets the private UserId
            this.Name = name;
            this.Email = email;
            this.PasswordHash = passwordHash;
            this.Role = role;
        }
        public RegisteredUser(string role)
        {
            this.Role = role;
            
            this.UserId = 0; 
            this.Name = string.Empty;
            this.Email = string.Empty;
            this.PasswordHash = string.Empty;
        }

        // Returns the role of the user, essential for UI access control (RBAC).
        public string GetRole() { return this.Role; }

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

    }
}
