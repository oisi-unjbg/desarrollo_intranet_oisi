using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Academic.ViewModels.StudentInformation
{
    public class ReservationRequestViewModel
    {
        [Required]
        public string Receipt { get; set; }

        [Required]
        public IFormFile File { get; set; }
    }
    public class ExtemporaneousViewModel
    {
        [Required]
        public string Receipt { get; set; }
    }
}
