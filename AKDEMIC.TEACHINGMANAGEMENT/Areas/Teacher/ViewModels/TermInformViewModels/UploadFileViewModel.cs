using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.TermInformViewModels
{
    public class UploadFileViewModel
    {
        public Guid TermInformId { get; set; }
        public Guid? SectionId { get; set; }
        public IFormFile File { get; set; }
    }
}
