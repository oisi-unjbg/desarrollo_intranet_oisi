using System;

namespace AKDEMIC.LAURASSIA.Services.Zoom.Models
{
    public class AddMeetingModel
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public DateTime StartTime { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }
    }
}
