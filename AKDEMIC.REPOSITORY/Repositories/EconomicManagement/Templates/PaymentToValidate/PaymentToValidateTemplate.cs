using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Templates.PaymentToValidate
{
    public class PaymentToValidateTemplate
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string UserId { get; set; }
        public string User { get; set; }
        public string Name { get; set; }
        public Guid? ConceptId { get; set; }
        public string Date { get; set; }
        public bool HasPayments { get; set; }
    }
}
