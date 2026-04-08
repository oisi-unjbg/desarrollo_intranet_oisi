using AKDEMIC.ECONOMICMANAGEMENT.Helpers;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models
{
    public class IssuanceResult
    {
        public ConstantHelpers.Efact.DocumentStatus DocumentStatus { get; set; }
        public string Message { get; set; }
        public string TicketId { get; set; }
    }
}