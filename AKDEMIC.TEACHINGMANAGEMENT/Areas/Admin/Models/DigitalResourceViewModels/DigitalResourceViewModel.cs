using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.DigitalResourceViewModels
{
    public class DigitalResourceViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Sorter { get; set; }
        public List<Guid> CareerId { get; set; }
        public IFormFile File { get; set; }
        public byte filter_career { get; set; }
    }
}
