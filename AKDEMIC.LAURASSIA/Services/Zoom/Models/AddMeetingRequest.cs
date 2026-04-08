using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.Services.Zoom.Models
{
    public class AddMeetingRequest
    {
        public string topic { get; set; }
        public int type { get; set; }
        public DateTime start_time { get; set; }
        public int duration { get; set; }
        public string timezone { get; set; }
        public string password { get; set; }
        public string agenda { get; set; }
        public SettingsRequest settings { get; set; }
    }

    public class SettingsRequest
    {
        public bool meeting_authentication { get; set; }
        public bool host_video { get; set; }
        public bool participant_video { get; set; }
        public int approval_type { get; set; }
        public int registration_type { get; set; }
        public string auto_recording { get; set; }
        public bool enforce_login { get; set; }
        public List<string> global_dial_in_countries { get; set; }
        public bool registrants_email_notification { get; set; }
    }
}
