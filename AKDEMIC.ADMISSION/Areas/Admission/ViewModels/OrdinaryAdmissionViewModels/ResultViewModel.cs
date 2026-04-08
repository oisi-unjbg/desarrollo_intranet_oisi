using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.OrdinaryAdmissionViewModels
{
    public class ResultViewModel
    {
        public Guid ApplicationTermId { get; set; }
        public IFormFile OriginalFile { get; set; }
        public IFormFile FormattedFile { get; set; }
    }
}
