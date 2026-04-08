using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.NonActivityViewModels
{
    public class NewNonActivityViewModel
    {
        public Guid Id { get; set; }
        public Guid NonActivityId { get; set; }
        public string Commentary { get; set; }
        public decimal TotalHours { get; set; }
        public IFormFile File { get; set; }
    }
}
