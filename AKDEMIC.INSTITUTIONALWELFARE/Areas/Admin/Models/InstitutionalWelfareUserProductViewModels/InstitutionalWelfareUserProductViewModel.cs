using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareUserProductViewModels
{
    public class InstitutionalWelfareUserProductViewModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public Guid InstitutionalWelfareProductId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int Quantity { get; set; }
        public bool WasReturned { get; set; }
        public string Commentary { get; set; }
    }
}
