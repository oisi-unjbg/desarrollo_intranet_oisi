using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models
{
    public class AuthenticationResult
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
    }
}