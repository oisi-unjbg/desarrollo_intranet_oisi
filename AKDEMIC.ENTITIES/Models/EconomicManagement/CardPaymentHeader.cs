using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using System;
using System.Collections.Generic;
using System.Text;

namespace AKDEMIC.ENTITIES.Models.EconomicManagement
{
    public class CardPaymentHeader : Entity, ITimestamp
    {
        public Guid Id { get; set; }

        public string TransactionId { get; set; } //ID único de la transacción del sistema IziPay
        public DateTime? TransactionDate { get; set; }

        public decimal TotalAmount { get; set; } //Importe de la transacción Formato ####.## (dos decimales separados por punto)
        public string Currency { get; set; } //Moneda de la transacción

        public string Status { get; set; } = ConstantHelpers.IziPay.Status.RUNNING; //Estado
        public string CardBrand { get; set; } //Marca de la tarjeta
        public string CardNumber { get; set; } //Número de tarjeta truncado.

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public Guid? InvoiceId { get; set; }
        public Invoice Invoice { get; set; }

        public ICollection<CardPaymentDetail> CardPaymentDetails { get; set; }
    }
}
