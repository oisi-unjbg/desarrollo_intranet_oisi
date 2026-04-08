using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels
{
    public class PaymentViewModel
    {
        public Guid Id { get; set; }
        public Guid EntityId { get; set; }
        public Guid? InvoiceId { get; set; }
        public string UserId { get; set; }
        public string OperationCodeB { get; set; }
        public string PayDateTime { get; set; }
        public string Description { get; set; }
        public decimal Discount { get; set; } = 0.00M;
        public decimal IgvAmount { get; set; } = 0.00M;
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public decimal LateCharge { get; set; } = 0.00M;
        public decimal Quantity { get; set; } = 1;
        public byte Status { get; set; } = ConstantHelpers.PAYMENT.STATUS.PENDING;
        public decimal SubTotal { get; set; } = 0.00M;
        public decimal Total { get; set; } = 0.00M;
        public byte Type { get; set; } = 0;
    }
}
