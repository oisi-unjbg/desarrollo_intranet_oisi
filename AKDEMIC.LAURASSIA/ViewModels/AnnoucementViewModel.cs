using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class AnnouncementViewModel
    {
        public Guid? AnnouncementId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(140, ErrorMessage = "FieldMaxLength")]
        public String Title { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(500, ErrorMessage = "FieldMaxLength")]
        public String Content { get; set; }

        public String State { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public DateTime DateBegin { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public DateTime DateEnd { get; set; }

        public Guid SectionId { get; set; }
    }
}