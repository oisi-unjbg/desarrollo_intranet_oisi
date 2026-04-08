using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TermInformViewModels
{
    public class AttachSolicitudeViewModel
    {
        public Guid TermInformId { get; set; }
        public Guid? SectionId { get; set; }
        public string TeacherId { get; set; }

        [Display(Name = "Sílabo")]
        public IFormFile File { get; set; }
    }
}
