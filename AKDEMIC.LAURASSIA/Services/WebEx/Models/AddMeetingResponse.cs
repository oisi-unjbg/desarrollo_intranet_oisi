namespace AKDEMIC.LAURASSIA.Services.WebEx.Models
{
    public class AddMeetingResponse
    {
        public string meetingKey { get; set; }
        public string hostUrl { get; set; }
        public string attendeeUrl { get; set; }
        public string guestToken { get; set; }
    }
}
