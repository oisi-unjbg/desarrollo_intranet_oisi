using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareUserProductViewModels
{
    public class PaymentViewModel
    {
        public Guid InstitutionalWelfareUserProductId { get; set; }

        public decimal PaymentAmount { get; set; }
    }
}
