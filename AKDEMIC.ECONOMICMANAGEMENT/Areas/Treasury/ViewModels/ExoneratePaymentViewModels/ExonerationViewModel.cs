using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.ExoneratePaymentViewModels
{
    public class ExonerationViewModel
    {
        public string UserId { get; set; }

        public List<Guid> Payments { get; set; }

        public string Observations { get; set; }

        public IFormFile File { get; set; }
    }
}
