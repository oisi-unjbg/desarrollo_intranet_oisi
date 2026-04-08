using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.TransparencyManagementDocumentViewModels
{
    public class ManagementDocumentViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public IFormFile File { get; set; }
        public bool IsLink { get; set; }
    }
}
