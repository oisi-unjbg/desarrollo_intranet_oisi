using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.TransparencyScholarshipViewModels
{
    public class TransparencyScholarshipViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public IFormFile File { get; set; }
        public string Url { get; set; }
        public bool IsFile { get; set; }
    }
}
