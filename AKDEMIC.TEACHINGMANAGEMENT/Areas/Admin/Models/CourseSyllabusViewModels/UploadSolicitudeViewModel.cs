using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseSyllabusViewModels
{
    public class UploadSolicitudeViewModel
    {
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public Guid SyllabusRequestId { get; set; }
        public IFormFile File { get; set; }
    }
}
