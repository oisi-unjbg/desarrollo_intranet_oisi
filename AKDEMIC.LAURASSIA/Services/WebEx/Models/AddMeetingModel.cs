using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.Services.WebEx.Models
{
    public class AddMeetingModel
    {
        public string Name { get; set; }
        public string Greeting { get; set; }
        public int MaxNumberUsers { get; set; }
        public string StartDate { get; set; } 
        public string Duration { get; set; }
        public string TimeZoneID => "10";
        public List<Attendee> Attendees { get; set; }
    }

    public class Attendee { 
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
