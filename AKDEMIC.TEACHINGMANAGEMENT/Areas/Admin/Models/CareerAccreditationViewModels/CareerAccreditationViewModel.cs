using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CareerAccreditationViewModels
{
    public class CareerAccreditationViewModel
    {
        public Guid? Id { get; set; }
        public Guid CareerId { get; set; }
        public string Description { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public IFormFile File { get; set; }
        public string FileUrl { get; set; }
    }
}
