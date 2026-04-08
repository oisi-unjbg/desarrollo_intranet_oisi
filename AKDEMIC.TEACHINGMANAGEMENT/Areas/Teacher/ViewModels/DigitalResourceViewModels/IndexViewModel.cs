using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.DigitalResourceViewModels
{
    public class IndexViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string Sorter { get; set; }
        public Guid CareerId { get; set; }
        public IFormFile File { get; set; }
    }
}
