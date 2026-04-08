using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.Services.Zoom.Models
{
    public class AddMeetingRegistrantResponse
    {
        public string registrant_id { get; set; }
        public double id { get; set; }
        public string topic { get; set; }
        public DateTime start_time { get; set; }
        public string join_url { get; set; }
        public int code { get; set; }
        public string message { get; set; }
        public List<Error> errors { get; set; }
    }

    public class Error
    {
        public string field { get; set; }
        public string message { get; set; }
    }
}
