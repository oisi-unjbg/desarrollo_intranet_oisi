using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ApiModels
{
    public class PayDebtModel
    {
        public Guid Id { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Receipt { get; set; }
        public string Observation { get; set; }
    }
}
