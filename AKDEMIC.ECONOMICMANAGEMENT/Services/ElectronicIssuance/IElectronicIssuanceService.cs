using System.Threading.Tasks;
using AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance
{
    public interface IElectronicIssuanceService
    {
        Task<IssuanceResult> SendInvoice(Invoice invoice);
        Task<IssuanceResult> SendBallot(Invoice invoice);
        Task<IssuanceResult> SendCreditNote(CreditNote creditNote);
        Task<IssuanceResult> QueryTicket(string ticket);
        Task<string> GetCdr(string ticket);
    }
}