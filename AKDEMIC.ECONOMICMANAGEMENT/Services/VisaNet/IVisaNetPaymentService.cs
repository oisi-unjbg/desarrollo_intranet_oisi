using AKDEMIC.ECONOMICMANAGEMENT.Services.VisaNet.Models;
using System.Net.Http;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.VisaNet
{
    public interface IVisaNetPaymentService
    {
        Task<SessionKeyResponseModel> GetSecurityToken(string totalAmount, string merchantId , string uriBase, string visaCredentials);
        Task<VisaApiReesponse> SendVisaBill(string mainToken, string amount, string apiResponseToken, int purchaseNumber , string merchantId, string uriBase);
    }
}