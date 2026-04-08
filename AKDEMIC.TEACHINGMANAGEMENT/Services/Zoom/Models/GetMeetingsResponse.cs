using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom.Models
{
    public class GetMeetingsResponse
    {
        public string from { get; set; }
        public List<MeetingDetail> meetings { get; set; }
        public string next_page_token { get; set; }
        public int page_count { get; set; }
        public int page_size { get; set; }
        public string to { get; set; }
        public int total_records { get; set; }
    }

    public class MeetingDetail
    {
        public int duration { get; set; }
        public DateTime end_time { get; set; }
        public string host_id { get; set; }
        public string id { get; set; }
        public int participants_count { get; set; }
        public DateTime start_time { get; set; }
        public string topic { get; set; }
        public int total_minutes { get; set; }
        public int type { get; set; }
        public string user_email { get; set; }
        public string user_name { get; set; }
        public string uuid { get; set; }
    }
}
