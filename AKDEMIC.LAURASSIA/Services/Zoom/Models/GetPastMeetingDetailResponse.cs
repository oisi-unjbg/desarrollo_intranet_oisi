using System;

namespace AKDEMIC.LAURASSIA.Services.Zoom.Models
{
    public class GetPastMeetingDetailResponse
    {
        public string uuid { get; set; }
        public long id { get; set; }
        public string host_id { get; set; }
        public int type { get; set; }
        public string topic { get; set; }
        public string user_name { get; set; }
        public string user_email { get; set; }
        public DateTime start_time { get; set; }
        public DateTime end_time { get; set; }
        public int duration { get; set; }
        public int total_minutes { get; set; }
        public int participants_count { get; set; }
        public string dept { get; set; }
    }
}
