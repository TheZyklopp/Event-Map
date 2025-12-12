using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class Admin : RegisteredUser
    {

        public Admin(int userId, string name, string email, string passwordHash)
            : base(userId, name, email, passwordHash, "Admin")
        {
        }

        public Admin():base("Admin")
        {
        }


        public string GetRole()
        {  return "Admin"; }
        public void CreateEvent(Event e) { }
        public void EditEvent(Event e) { }
        public void DeleteEvent(int eventID)
        {
            // CRITICAL STEP: Instantiate or retrieve the EventManager/DatabaseManager
            // In a real application, the manager should be injected or passed via constructor.

            // For demonstration, we use a temporary manager instance:
            var dbManager = new DatabaseManager();
            var eventManager = new EventManager(dbManager);

            try
            {


                // 1. Execute the delete operation via the EventManager
                eventManager.DeleteEvent(eventID);

                // 2.Logging (For security audits)
                System.Diagnostics.Debug.WriteLine($"Admin '{this.Name}' (ID: {this.UserId}) successfully deleted Event ID: {eventID}");
            }
            catch (Exception ex)
            {
                // Handle database or manager errors
                throw new Exception($"Failed to delete Event ID {eventID}: {ex.Message}", ex);
            }
        }
    }


    
}
