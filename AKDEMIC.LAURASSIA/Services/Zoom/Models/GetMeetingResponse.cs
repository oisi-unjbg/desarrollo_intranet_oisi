using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.Services.Zoom.Models
{
    public class GetMeetingResponse
    {
        public string agenda { get; set; }
        public DateTime created_at { get; set; }
        public int duration { get; set; }
        public string encrypted_password { get; set; }
        public string h323_password { get; set; }
        public string host_id { get; set; }
        public long id { get; set; }
        public string join_url { get; set; }
        public string password { get; set; }
        public string pstn_password { get; set; }
        public string registration_url { get; set; }
        public Settings settings { get; set; }
        public DateTime start_time { get; set; }
        public string start_url { get; set; }
        public string status { get; set; }
        public string timezone { get; set; }
        public string topic { get; set; }
        public int type { get; set; }
        public string uuid { get; set; }
        public int code { get; set; }
        public string message { get; set; }
    }

    public class Settings
    {
        public string alternative_hosts { get; set; }
        public int approval_type { get; set; }
        public string audio { get; set; }
        public string auto_recording { get; set; }
        public bool close_registration { get; set; }
        public bool cn_meeting { get; set; }
        public string contact_email { get; set; }
        public string contact_name { get; set; }
        public bool enforce_login { get; set; }
        public string enforce_login_domains { get; set; }
        public List<string> global_dial_in_countries { get; set; }
        public List<GlobalDialInNumber> global_dial_in_numbers { get; set; }
        public bool host_video { get; set; }
        public bool in_meeting { get; set; }
        public bool join_before_host { get; set; }
        public bool meeting_authentication { get; set; }
        public bool mute_upon_entry { get; set; }
        public bool participant_video { get; set; }
        public bool registrants_confirmation_email { get; set; }
        public bool registrants_email_notification { get; set; }
        public bool request_permission_to_unmute_participants { get; set; }
        public bool use_pmi { get; set; }
        public bool waiting_room { get; set; }
        public bool watermark { get; set; }
    }
}
