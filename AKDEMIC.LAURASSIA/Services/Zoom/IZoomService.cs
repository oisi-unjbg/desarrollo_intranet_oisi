using AKDEMIC.LAURASSIA.Services.Zoom.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.Services.Zoom
{
    public interface IZoomService
    {
        Task FinishMeeting(string meetingId);
        Task DeleteMeeting(string meetingId);
        Task<string> GetUserId(string email);
        Task<GetMeetingResponse> GetMeeting(string meetingId);
        Task<AddMeetingResponse> AddMeeting(AddMeetingModel model);
        Task<VirtualClassReport> GetReport(string meetingId, string userId, DateTime datetime);
        Task<List<RecordingsResult>> GetMeetingRecordings(string meetingId, string userId, DateTime from);
        Task<AddMeetingRegistrantResponse> AddMeetingRegistrant(AddMeetingRegistrantRequest model, string meetingId);
    }
}
