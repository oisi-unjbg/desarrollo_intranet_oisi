using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentReservationViewModels
{
    public class EnrollmentReservationViewModel
    {
        public Guid Id { get; set; }
        public IFormFile File { get; set; }
    }
}
