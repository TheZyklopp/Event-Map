using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class RegisteredUser : IUser
    {
        //private string name;
        //private double latitude;
        //private double longitude;
        //private List<Event> joinedEvents = new List<Event>();

        public string GetRole() { return "Registered User"; }
        //    public string GetName();
        //    public (double, double) GetLocation() { }
        public List<Event> BrowseEvents()
        {
            // Logic to return events
            return new List<Event>();
        }        //    public void JoinEvent(Event e) { }
        //    public void LeaveEvent(Event e) { }
        //    public List<Event> GetJoinedEvents() { }
        //    public Admin PromoteToAdmin();
        //}

        [Key]
        // [Key] tells the database: "This is the unique ID" (Primary Key)
        public int UserId { get; private set; }

        public DateTime CreatedAt { get; private set; } = DateTime.Now;
        [Required]
        public string PasswordHash { get; set; } // We store the password encrypted


        [Required]
        [StringLength(100)]
        // [Required] means: This field cannot be empty in the database
        // [StringLength] means: Maximum 100 characters allowed
        public string Username { get; set; }
        [Required]
        [EmailAddress]
        // Checks if it is a real email format
        public string Email { get; set; }

    }
}
