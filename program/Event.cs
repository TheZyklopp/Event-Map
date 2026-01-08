using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class Event
    {

        public int EventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
        public int ParticipantLimit { get; set; }
        public string Link { get; set; }

        // In-memory list of users that are registered for this event
        private List<RegisteredUser> participants = new List<RegisteredUser>();


        

        public void AddPaticipant(RegisteredUser user)
        // Adds a participant if they are not already in the list

        {
            if (user == null)
                    throw new ArgumentNullException(nameof(user));

                // NOTE: Contains() uses reference equality by default.
                // This is OK if you always use the same RegisteredUser objects.
                if (!participants.Contains(user))
                {
                    participants.Add(user);
                }
            }



        

        public void RemovePaticipant(RegisteredUser user)
            // if they are already logged in, remove them 
        {
            if (user == null)
                return;

            participants.Remove(user);

        }

        /// Returns a copy of the participant list.
        public IReadOnlyList<RegisteredUser> GetParticipants()
        {
            return participants.AsReadOnly();
        }
    }
}
