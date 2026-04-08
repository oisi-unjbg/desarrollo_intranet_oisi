using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.LAURASSIA.Services.WebEx.Models;

namespace AKDEMIC.LAURASSIA.Services.WebEx
{
    public interface IWebExService
    {
        Task<string> AddMeeting(WebExCredential config, AddMeetingModel model);
        Task<string> GetHostUrlMeeting(WebExCredential config, string id);
        Task<string> GetJoinUrlMeeting(WebExCredential config, string id, string name, string email, string password);
        Task<List<RecordingsResult>> GetRecordings(WebExCredential config, string id);
        Task<VirtualClassReport> GetAttendeeHistory(WebExCredential config, string id);
        Task<string> GetTeleconferenceSession(WebExCredential config, string id);
        Task DeleteMeeting(WebExCredential config, string id);
        Task<string> GetLoginUrlUser(WebExCredential config);
    }
}
