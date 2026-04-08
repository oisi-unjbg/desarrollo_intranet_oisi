using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ScholarshipViewModels
{
    public class FormatViewModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string FilePath { get; set; }
        public IFormFile File { get; set; }
        public int ToDo { get; set; }
    }
}
