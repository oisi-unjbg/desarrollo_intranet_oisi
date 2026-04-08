using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentRectificationViewModels
{
    public class ConfirmViewModel
    {
        public Guid Id { get; set; }

        public string Observations { get; set; }

        //[Required]
        public IFormFile File { get; set; }
    }
}
